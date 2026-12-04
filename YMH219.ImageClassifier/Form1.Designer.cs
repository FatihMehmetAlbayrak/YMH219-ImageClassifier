#nullable enable
namespace YMH219.ImageClassifier;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblModelStatus = null!;
    private Button btnLoadModel = null!;

    private FlowLayoutPanel pnlToolbar = null!;
    private Button btnSelectImage = null!;
    private Button btnBatchFolder = null!;
    private Button btnCancelBatch = null!;
    private CheckBox chkIncludeSubfolders = null!;
    private Button btnExport = null!;
    private Button btnClear = null!;

    private SplitContainer splitMain = null!;
    private GroupBox grpPreview = null!;
    private PictureBox picPreview = null!;
    private Label lblImageInfo = null!;

    private Panel pnlRight = null!;
    private GroupBox grpPrediction = null!;
    private Label lblPredictedCaption = null!;
    private Label lblPredictedValue = null!;
    private Label lblConfidenceCaption = null!;
    private Label lblConfidenceValue = null!;
    private ProgressBar prgConfidence = null!;
    private Label lblInferenceTime = null!;

    private GroupBox grpAllScores = null!;
    private DataGridView dgvScores = null!;

    private GroupBox grpBatchResults = null!;
    private Panel pnlBatchFilter = null!;
    private Label lblFilterCaption = null!;
    private ComboBox cmbFilterCategory = null!;
    private DataGridView dgvBatch = null!;

    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatus = null!;
    private ToolStripProgressBar prgBatch = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblModelStatus = new Label();
        btnLoadModel = new Button();
        pnlToolbar = new FlowLayoutPanel();
        btnSelectImage = new Button();
        btnBatchFolder = new Button();
        btnCancelBatch = new Button();
        chkIncludeSubfolders = new CheckBox();
        btnExport = new Button();
        btnClear = new Button();
        splitMain = new SplitContainer();
        grpPreview = new GroupBox();
        picPreview = new PictureBox();
        lblImageInfo = new Label();
        pnlRight = new Panel();
        grpBatchResults = new GroupBox();
        pnlBatchFilter = new Panel();
        lblFilterCaption = new Label();
        cmbFilterCategory = new ComboBox();
        dgvBatch = new DataGridView();
        grpAllScores = new GroupBox();
        dgvScores = new DataGridView();
        grpPrediction = new GroupBox();
        lblInferenceTime = new Label();
        prgConfidence = new ProgressBar();
        lblConfidenceValue = new Label();
        lblConfidenceCaption = new Label();
        lblPredictedValue = new Label();
        lblPredictedCaption = new Label();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        prgBatch = new ToolStripProgressBar();

        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpPreview.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
        pnlRight.SuspendLayout();
        grpBatchResults.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBatch).BeginInit();
        grpAllScores.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvScores).BeginInit();
        grpPrediction.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(24, 49, 83);
        pnlHeader.Controls.Add(btnLoadModel);
        pnlHeader.Controls.Add(lblModelStatus);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(16, 10, 16, 10);
        pnlHeader.Size = new Size(1060, 64);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(16, 16);
        lblTitle.Text = "ML.NET Görüntü Sınıflandırıcı";

        btnLoadModel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLoadModel.BackColor = Color.FromArgb(45, 92, 150);
        btnLoadModel.FlatAppearance.BorderSize = 0;
        btnLoadModel.FlatStyle = FlatStyle.Flat;
        btnLoadModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLoadModel.ForeColor = Color.White;
        btnLoadModel.Location = new Point(900, 14);
        btnLoadModel.Size = new Size(140, 34);
        btnLoadModel.Text = "Model Seç (.zip)";
        btnLoadModel.UseVisualStyleBackColor = false;
        btnLoadModel.Click += btnLoadModel_Click;

        lblModelStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblModelStatus.AutoSize = false;
        lblModelStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblModelStatus.ForeColor = Color.FromArgb(167, 243, 208);
        lblModelStatus.Location = new Point(470, 20);
        lblModelStatus.Size = new Size(420, 24);
        lblModelStatus.Text = "Model durumu kontrol ediliyor...";
        lblModelStatus.TextAlign = ContentAlignment.MiddleRight;

        // pnlToolbar
        pnlToolbar.BackColor = Color.FromArgb(241, 245, 249);
        pnlToolbar.Controls.Add(btnSelectImage);
        pnlToolbar.Controls.Add(btnBatchFolder);
        pnlToolbar.Controls.Add(btnCancelBatch);
        pnlToolbar.Controls.Add(chkIncludeSubfolders);
        pnlToolbar.Controls.Add(btnExport);
        pnlToolbar.Controls.Add(btnClear);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 64);
        pnlToolbar.Padding = new Padding(12, 8, 12, 8);
        pnlToolbar.Size = new Size(1060, 52);

        btnSelectImage.BackColor = Color.FromArgb(13, 110, 253);
        btnSelectImage.FlatAppearance.BorderSize = 0;
        btnSelectImage.FlatStyle = FlatStyle.Flat;
        btnSelectImage.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSelectImage.ForeColor = Color.White;
        btnSelectImage.Margin = new Padding(4, 2, 8, 2);
        btnSelectImage.Size = new Size(190, 34);
        btnSelectImage.Text = "Görüntü Seç ve Tahmin Et";
        btnSelectImage.UseVisualStyleBackColor = false;
        btnSelectImage.Click += btnSelectImage_Click;

        btnBatchFolder.BackColor = Color.FromArgb(25, 135, 84);
        btnBatchFolder.FlatAppearance.BorderSize = 0;
        btnBatchFolder.FlatStyle = FlatStyle.Flat;
        btnBatchFolder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBatchFolder.ForeColor = Color.White;
        btnBatchFolder.Margin = new Padding(0, 2, 8, 2);
        btnBatchFolder.Size = new Size(185, 34);
        btnBatchFolder.Text = "Klasörden Toplu Tahmin";
        btnBatchFolder.UseVisualStyleBackColor = false;
        btnBatchFolder.Click += btnBatchFolder_Click;

        btnCancelBatch.BackColor = Color.FromArgb(220, 53, 69);
        btnCancelBatch.Enabled = false;
        btnCancelBatch.FlatAppearance.BorderSize = 0;
        btnCancelBatch.FlatStyle = FlatStyle.Flat;
        btnCancelBatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCancelBatch.ForeColor = Color.White;
        btnCancelBatch.Margin = new Padding(0, 2, 8, 2);
        btnCancelBatch.Size = new Size(75, 34);
        btnCancelBatch.Text = "İptal";
        btnCancelBatch.UseVisualStyleBackColor = false;
        btnCancelBatch.Click += btnCancelBatch_Click;

        chkIncludeSubfolders.AutoSize = true;
        chkIncludeSubfolders.Font = new Font("Segoe UI", 9F);
        chkIncludeSubfolders.Margin = new Padding(0, 9, 10, 2);
        chkIncludeSubfolders.Text = "Alt Klasörler";
        chkIncludeSubfolders.UseVisualStyleBackColor = true;

        btnExport.BackColor = Color.FromArgb(108, 117, 125);
        btnExport.Enabled = false;
        btnExport.FlatAppearance.BorderSize = 0;
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnExport.ForeColor = Color.White;
        btnExport.Margin = new Padding(0, 2, 8, 2);
        btnExport.Size = new Size(210, 34);
        btnExport.Text = "Sonuçları Kaydet (.csv/.json/.txt)";
        btnExport.UseVisualStyleBackColor = false;
        btnExport.Click += btnExport_Click;

        btnClear.BackColor = Color.White;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9.5F);
        btnClear.Margin = new Padding(0, 2, 8, 2);
        btnClear.Size = new Size(100, 34);
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;

        // splitMain
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 116);
        splitMain.Name = "splitMain";
        splitMain.Padding = new Padding(12);
        splitMain.Size = new Size(1060, 560);
        splitMain.SplitterDistance = 420;
        splitMain.SplitterWidth = 8;

        // grpPreview
        grpPreview.Controls.Add(picPreview);
        grpPreview.Controls.Add(lblImageInfo);
        grpPreview.Dock = DockStyle.Fill;
        grpPreview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpPreview.Padding = new Padding(10);
        grpPreview.Text = "Seçilen Görüntü (Sürükle-Bırak Destekli)";

        picPreview.AllowDrop = true;
        picPreview.BackColor = Color.White;
        picPreview.BorderStyle = BorderStyle.FixedSingle;
        picPreview.Dock = DockStyle.Fill;
        picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        picPreview.DragEnter += picPreview_DragEnter;
        picPreview.DragDrop += picPreview_DragDrop;

        lblImageInfo.Dock = DockStyle.Bottom;
        lblImageInfo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblImageInfo.ForeColor = Color.DimGray;
        lblImageInfo.Height = 42;
        lblImageInfo.Text = "Henüz görüntü seçilmedi.";
        lblImageInfo.TextAlign = ContentAlignment.MiddleLeft;

        splitMain.Panel1.Controls.Add(grpPreview);

        // pnlRight
        pnlRight.Controls.Add(grpBatchResults);
        pnlRight.Controls.Add(grpAllScores);
        pnlRight.Controls.Add(grpPrediction);
        pnlRight.Dock = DockStyle.Fill;

        // grpPrediction
        grpPrediction.Controls.Add(lblInferenceTime);
        grpPrediction.Controls.Add(prgConfidence);
        grpPrediction.Controls.Add(lblConfidenceValue);
        grpPrediction.Controls.Add(lblConfidenceCaption);
        grpPrediction.Controls.Add(lblPredictedValue);
        grpPrediction.Controls.Add(lblPredictedCaption);
        grpPrediction.Dock = DockStyle.Top;
        grpPrediction.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpPrediction.Height = 148;
        grpPrediction.Padding = new Padding(12);
        grpPrediction.Text = "Tahmin Sonucu";

        lblPredictedCaption.AutoSize = true;
        lblPredictedCaption.Font = new Font("Segoe UI", 9.5F);
        lblPredictedCaption.ForeColor = Color.DimGray;
        lblPredictedCaption.Location = new Point(16, 30);
        lblPredictedCaption.Text = "Tahmin Edilen Kategori:";

        lblPredictedValue.AutoSize = true;
        lblPredictedValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblPredictedValue.ForeColor = Color.FromArgb(13, 110, 253);
        lblPredictedValue.Location = new Point(16, 52);
        lblPredictedValue.Text = "-";

        lblConfidenceCaption.AutoSize = true;
        lblConfidenceCaption.Font = new Font("Segoe UI", 9.5F);
        lblConfidenceCaption.ForeColor = Color.DimGray;
        lblConfidenceCaption.Location = new Point(280, 30);
        lblConfidenceCaption.Text = "Güven Skoru:";

        lblConfidenceValue.AutoSize = true;
        lblConfidenceValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblConfidenceValue.ForeColor = Color.FromArgb(25, 135, 84);
        lblConfidenceValue.Location = new Point(280, 54);
        lblConfidenceValue.Text = "-";

        prgConfidence.Location = new Point(16, 98);
        prgConfidence.Size = new Size(570, 18);
        prgConfidence.Maximum = 100;

        lblInferenceTime.AutoSize = true;
        lblInferenceTime.Font = new Font("Segoe UI", 8.5F);
        lblInferenceTime.ForeColor = Color.Gray;
        lblInferenceTime.Location = new Point(16, 122);
        lblInferenceTime.Text = "Çıkarım Süresi: -";

        // grpAllScores
        grpAllScores.Controls.Add(dgvScores);
        grpAllScores.Dock = DockStyle.Top;
        grpAllScores.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpAllScores.Height = 175;
        grpAllScores.Padding = new Padding(10);
        grpAllScores.Text = "Tüm Sınıfların Güven Skorları";

        dgvScores.AllowUserToAddRows = false;
        dgvScores.AllowUserToDeleteRows = false;
        dgvScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvScores.BackgroundColor = Color.White;
        dgvScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvScores.Dock = DockStyle.Fill;
        dgvScores.ReadOnly = true;
        dgvScores.RowHeadersVisible = false;
        dgvScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvScores.Font = new Font("Segoe UI", 9.5F);

        // grpBatchResults
        grpBatchResults.Controls.Add(dgvBatch);
        grpBatchResults.Controls.Add(pnlBatchFilter);
        grpBatchResults.Dock = DockStyle.Fill;
        grpBatchResults.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpBatchResults.Padding = new Padding(10);
        grpBatchResults.Text = "Toplu Klasör Tahmin Sonuçları";

        pnlBatchFilter.Dock = DockStyle.Top;
        pnlBatchFilter.Height = 34;
        pnlBatchFilter.Controls.Add(cmbFilterCategory);
        pnlBatchFilter.Controls.Add(lblFilterCaption);

        lblFilterCaption.AutoSize = true;
        lblFilterCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblFilterCaption.Location = new Point(2, 6);
        lblFilterCaption.Text = "Kategori Filtresi:";

        cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterCategory.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        cmbFilterCategory.Location = new Point(110, 3);
        cmbFilterCategory.Size = new Size(160, 23);
        cmbFilterCategory.SelectedIndexChanged += cmbFilterCategory_SelectedIndexChanged;

        dgvBatch.AllowUserToAddRows = false;
        dgvBatch.AllowUserToDeleteRows = false;
        dgvBatch.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBatch.BackgroundColor = Color.White;
        dgvBatch.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvBatch.Dock = DockStyle.Fill;
        dgvBatch.ReadOnly = true;
        dgvBatch.RowHeadersVisible = false;
        dgvBatch.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBatch.Font = new Font("Segoe UI", 9.5F);
        dgvBatch.SelectionChanged += dgvBatch_SelectionChanged;

        splitMain.Panel2.Controls.Add(pnlRight);

        // statusStrip
        statusStrip.Items.AddRange([lblStatus, prgBatch]);
        lblStatus.Spring = true;
        lblStatus.Text = "Hazır.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        prgBatch.Size = new Size(160, 16);
        prgBatch.Visible = false;

        // Form1
        AllowDrop = true;
        KeyPreview = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1060, 700);
        Controls.Add(splitMain);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);
        MinimumSize = new Size(920, 620);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 - ML.NET Görüntü Sınıflandırıcı";
        DragEnter += picPreview_DragEnter;
        DragDrop += picPreview_DragDrop;

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlToolbar.ResumeLayout(false);
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpPreview.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
        pnlRight.ResumeLayout(false);
        grpBatchResults.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBatch).EndInit();
        grpAllScores.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvScores).EndInit();
        grpPrediction.ResumeLayout(false);
        grpPrediction.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
