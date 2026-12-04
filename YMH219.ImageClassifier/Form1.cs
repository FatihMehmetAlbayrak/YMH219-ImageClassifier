using System.Text.Json;
using YMH219.ImageClassifier.Exceptions;
using YMH219.ImageClassifier.Models;
using YMH219.ImageClassifier.Services;

namespace YMH219.ImageClassifier;

public partial class Form1 : Form
{
    private readonly IImageClassifierService _classifierService;
    private readonly IResultExporter _resultExporter;
    private readonly List<ImagePredictionResult> _currentResults = [];
    private BatchPredictionReport? _lastBatchReport;
    private CancellationTokenSource? _batchCts;
    private const float LowConfidenceThreshold = 0.60f;
    private static readonly string SettingsFilePath = Path.Combine(AppContext.BaseDirectory, "user-settings.json");

    public Form1()
        : this(new MlNetImageClassifierService(), new PredictionResultExporter())
    {
    }

    public Form1(IImageClassifierService classifierService, IResultExporter resultExporter)
    {
        _classifierService = classifierService;
        _resultExporter = resultExporter;

        InitializeComponent();
        ConfigureGrids();
        TryLoadDefaultModel();
    }

    private void ConfigureGrids()
    {
        dgvScores.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colLabel",
            HeaderText = "Kategori",
            FillWeight = 60
        });
        dgvScores.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colConfidence",
            HeaderText = "Güven Skoru",
            FillWeight = 40
        });

        dgvBatch.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colFile",
            HeaderText = "Dosya Adı",
            FillWeight = 40
        });
        dgvBatch.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colPred",
            HeaderText = "Tahmin",
            FillWeight = 25
        });
        dgvBatch.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colConf",
            HeaderText = "Güven",
            FillWeight = 20
        });
        dgvBatch.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colMs",
            HeaderText = "Süre (ms)",
            FillWeight = 15
        });

        cmbFilterCategory.Items.Add("Tümü");
        cmbFilterCategory.SelectedIndex = 0;
    }

    private void TryLoadDefaultModel()
    {
        var savedModelPath = LoadSavedModelPath();
        if (!string.IsNullOrWhiteSpace(savedModelPath) && File.Exists(savedModelPath))
        {
            LoadModelWithHandling(savedModelPath, showErrorDialog: false, persistPath: false);
            return;
        }

        var defaultModelPath = Path.Combine(AppContext.BaseDirectory, "Assets", "image-classifier-model.zip");
        if (!File.Exists(defaultModelPath))
        {
            SetModelStatus(false, "Varsayılan model bulunamadı. Lütfen 'Model Seç' ile yükleyin.");
            lblStatus.Text = "Uyarı: Varsayılan model bulunamadı.";
            return;
        }

        LoadModelWithHandling(defaultModelPath, showErrorDialog: false, persistPath: false);
    }

    private void LoadModelWithHandling(string modelPath, bool showErrorDialog, bool persistPath = true)
    {
        try
        {
            _classifierService.LoadModel(modelPath);
            SetModelStatus(true, $"Model Yüklü: {Path.GetFileName(modelPath)}");
            lblStatus.Text = $"Model başarıyla yüklendi: {modelPath}";
            if (persistPath)
            {
                SaveModelPath(modelPath);
            }
        }
        catch (ModelNotFoundException ex)
        {
            SetModelStatus(false, "Model yüklenemedi.");
            lblStatus.Text = ex.Message;
            if (showErrorDialog)
            {
                MessageBox.Show(ex.Message, "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            SetModelStatus(false, "Model yükleme hatası.");
            lblStatus.Text = ex.Message;
            if (showErrorDialog)
            {
                MessageBox.Show($"Beklenmeyen hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void SetModelStatus(bool loaded, string text)
    {
        lblModelStatus.Text = text;
        lblModelStatus.ForeColor = loaded
            ? Color.FromArgb(167, 243, 208)
            : Color.FromArgb(254, 202, 202);
    }

    private void btnLoadModel_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "ML.NET Model Dosyası Seçin",
            Filter = "ML.NET Model (*.zip)|*.zip|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            LoadModelWithHandling(dialog.FileName, showErrorDialog: true);
        }
    }

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sınıflandırılacak Görüntüyü Seçin",
            Filter = "Görüntü Dosyaları (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            ClassifySingleImage(dialog.FileName);
        }
    }

    public void ClassifySingleImage(string imagePath)
    {
        try
        {
            var result = _classifierService.Predict(imagePath);

            _currentResults.Clear();
            _currentResults.Add(result);
            _lastBatchReport = null;
            dgvBatch.Rows.Clear();

            DisplayPreviewImage(result.ImagePath);
            DisplayPredictionResult(result);
            btnExport.Enabled = true;
            lblStatus.Text = $"Tahmin tamamlandı: {result.FileName} -> {result.PredictedLabel} ({result.Confidence * 100f:F2}%)";
        }
        catch (ModelNotFoundException ex)
        {
            lblStatus.Text = ex.Message;
            MessageBox.Show(ex.Message, "Model Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidImageFileException ex)
        {
            lblStatus.Text = ex.Message;
            MessageBox.Show(ex.Message, "Geçersiz Görüntü", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"Hata: {ex.Message}";
            MessageBox.Show($"Tahmin sırasında bir hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnBatchFolder_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Toplu tahmin yapılacak görüntü klasörünü seçin"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await ClassifyFolderAsync(dialog.SelectedPath);
        }
    }

    public async Task ClassifyFolderAsync(string folderPath)
    {
        _batchCts?.Dispose();
        _batchCts = new CancellationTokenSource();

        ToggleBusy(true);
        btnCancelBatch.Enabled = true;
        prgBatch.Value = 0;
        prgBatch.Visible = true;
        lblStatus.Text = "Klasördeki görüntüler analiz ediliyor...";

        try
        {
            var progress = new Progress<int>(p => prgBatch.Value = Math.Clamp(p, 0, 100));
            var report = await _classifierService.PredictFolderAsync(
                folderPath,
                includeSubdirectories: chkIncludeSubfolders.Checked,
                progress: progress,
                cancellationToken: _batchCts.Token);

            _currentResults.Clear();
            _currentResults.AddRange(report.Results);
            _lastBatchReport = report;

            PopulateCategoryFilter(report.Results);
            RefreshBatchGrid();

            if (report.Results.Count > 0)
            {
                DisplayPreviewImage(report.Results[0].ImagePath);
                DisplayPredictionResult(report.Results[0]);
                btnExport.Enabled = true;
            }
            else
            {
                btnExport.Enabled = false;
            }

            var summary = $"Toplu tahmin tamamlandı: {report.Results.Count} başarılı";
            if (report.Errors.Count > 0)
            {
                summary += $", {report.Errors.Count} hatalı dosya atlandı.";
            }
            lblStatus.Text = summary;

            if (report.Results.Count == 0 && report.Errors.Count == 0)
            {
                MessageBox.Show(
                    "Seçilen klasörde desteklenen bir görüntü dosyası (.png, .jpg, .jpeg, .bmp, .gif) bulunamadı.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (OperationCanceledException)
        {
            lblStatus.Text = "Toplu tahmin kullanıcı tarafından iptal edildi.";
        }
        catch (ModelNotFoundException ex)
        {
            lblStatus.Text = ex.Message;
            MessageBox.Show(ex.Message, "Model Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (DirectoryNotFoundException ex)
        {
            lblStatus.Text = ex.Message;
            MessageBox.Show(ex.Message, "Klasör Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"Hata: {ex.Message}";
            MessageBox.Show($"Toplu tahmin sırasında hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnCancelBatch.Enabled = false;
            prgBatch.Visible = false;
            ToggleBusy(false);
        }
    }

    private void btnCancelBatch_Click(object? sender, EventArgs e)
    {
        btnCancelBatch.Enabled = false;
        lblStatus.Text = "İptal ediliyor...";
        _batchCts?.Cancel();
    }

    private void PopulateCategoryFilter(IReadOnlyList<ImagePredictionResult> results)
    {
        cmbFilterCategory.SelectedIndexChanged -= cmbFilterCategory_SelectedIndexChanged;
        cmbFilterCategory.Items.Clear();
        cmbFilterCategory.Items.Add("Tümü");

        foreach (var cat in results.Select(r => r.PredictedLabel).Distinct().OrderBy(c => c))
        {
            cmbFilterCategory.Items.Add(cat);
        }

        cmbFilterCategory.SelectedIndex = 0;
        cmbFilterCategory.SelectedIndexChanged += cmbFilterCategory_SelectedIndexChanged;
    }

    private void RefreshBatchGrid()
    {
        dgvBatch.Rows.Clear();
        var selectedFilter = cmbFilterCategory.SelectedItem?.ToString();

        var filtered = string.IsNullOrEmpty(selectedFilter) || selectedFilter == "Tümü"
            ? _currentResults
            : _currentResults.Where(r => r.PredictedLabel == selectedFilter);

        foreach (var r in filtered)
        {
            int rowIndex = dgvBatch.Rows.Add(
                r.FileName,
                r.PredictedLabel,
                $"{r.Confidence * 100f:F2}%",
                r.InferenceTime.TotalMilliseconds.ToString("F1"));
            dgvBatch.Rows[rowIndex].Tag = r;

            if (r.Confidence < LowConfidenceThreshold)
            {
                dgvBatch.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
            }
        }
    }

    private void cmbFilterCategory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RefreshBatchGrid();
    }

    private void dgvBatch_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvBatch.SelectedRows.Count == 0)
        {
            return;
        }

        if (dgvBatch.SelectedRows[0].Tag is ImagePredictionResult item)
        {
            DisplayPreviewImage(item.ImagePath);
            DisplayPredictionResult(item);
        }
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (_currentResults.Count == 0)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Tahmin Sonuçlarını Kaydet",
            Filter = "CSV Dosyası (*.csv)|*.csv|JSON Dosyası (*.json)|*.json|Metin Raporu (*.txt)|*.txt",
            FileName = $"tahmin_sonuclari_{DateTime.Now:yyyyMMdd_HHmmss}"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            if (_lastBatchReport is not null)
            {
                _resultExporter.Export(dialog.FileName, _lastBatchReport);
            }
            else
            {
                _resultExporter.Export(dialog.FileName, _currentResults);
            }
            lblStatus.Text = $"Sonuçlar kaydedildi: {dialog.FileName}";
            MessageBox.Show("Tahmin sonuçları başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"Kaydetme hatası: {ex.Message}";
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        _currentResults.Clear();
        _lastBatchReport = null;
        dgvScores.Rows.Clear();
        dgvBatch.Rows.Clear();

        picPreview.Image?.Dispose();
        picPreview.Image = null;

        lblImageInfo.Text = "Henüz görüntü seçilmedi.";
        lblPredictedValue.Text = "-";
        lblConfidenceValue.Text = "-";
        prgConfidence.Value = 0;
        lblInferenceTime.Text = "Çıkarım Süresi: -";
        btnExport.Enabled = false;
        lblStatus.Text = "Temizlendi. Yeni tahmin için hazır.";
    }

    private void DisplayPreviewImage(string imagePath)
    {
        byte[] bytes = File.ReadAllBytes(imagePath);
        using var ms = new MemoryStream(bytes);
        using var temp = Image.FromStream(ms);

        picPreview.Image?.Dispose();
        picPreview.Image = new Bitmap(temp);
        lblImageInfo.Text = $"{Path.GetFileName(imagePath)}  |  {temp.Width}x{temp.Height} px  |  {bytes.Length / 1024.0:F1} KB";
    }

    private void DisplayPredictionResult(ImagePredictionResult result)
    {
        lblPredictedValue.Text = result.PredictedLabel;
        lblConfidenceValue.Text = $"{result.Confidence * 100f:F2}%";
        prgConfidence.Value = Math.Clamp((int)Math.Round(result.Confidence * 100f), 0, 100);
        lblInferenceTime.Text = $"Çıkarım Süresi: {result.InferenceTime.TotalMilliseconds:F1} ms";

        dgvScores.Rows.Clear();
        foreach (var score in result.AllScores)
        {
            dgvScores.Rows.Add(score.Label, score.PercentageText);
        }
    }

    private void ToggleBusy(bool busy)
    {
        btnSelectImage.Enabled = !busy;
        btnBatchFolder.Enabled = !busy;
        btnLoadModel.Enabled = !busy;
        btnClear.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private void picPreview_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void picPreview_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            if (Directory.Exists(files[0]))
            {
                _ = ClassifyFolderAsync(files[0]);
            }
            else
            {
                ClassifySingleImage(files[0]);
            }
        }
    }

    private static string? LoadSavedModelPath()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                return null;
            }
            var json = File.ReadAllText(SettingsFilePath);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("LastModelPath", out var prop)
                ? prop.GetString()
                : null;
        }
        catch
        {
            return null;
        }
    }

    private static void SaveModelPath(string modelPath)
    {
        try
        {
            var payload = JsonSerializer.Serialize(new { LastModelPath = Path.GetFullPath(modelPath) });
            File.WriteAllText(SettingsFilePath, payload);
        }
        catch
        {
            // Ayar dosyasi yazilamazsa sessizce devam et.
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.V && Clipboard.ContainsImage())
        {
            using var img = Clipboard.GetImage();
            if (img is not null)
            {
                var tempPath = Path.Combine(Path.GetTempPath(), $"ymh219_paste_{DateTime.Now:yyyyMMdd_HHmmssfff}.png");
                img.Save(tempPath, System.Drawing.Imaging.ImageFormat.Png);
                ClassifySingleImage(tempPath);
                e.Handled = true;
            }
        }
        base.OnKeyDown(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _batchCts?.Cancel();
        _batchCts?.Dispose();
        picPreview.Image?.Dispose();
        _classifierService.Dispose();
        base.OnFormClosed(e);
    }
}
