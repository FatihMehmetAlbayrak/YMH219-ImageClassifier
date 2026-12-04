using System.Diagnostics;
using Microsoft.ML;
using Microsoft.ML.Data;
using YMH219.ImageClassifier.Exceptions;
using YMH219.ImageClassifier.Models;

namespace YMH219.ImageClassifier.Services;

/// <summary>
/// ML.NET-backed image classifier supporting single-image and batch-folder prediction.
/// </summary>
public sealed class MlNetImageClassifierService : IImageClassifierService
{
    private static readonly string[] DefaultExtensions = [".png", ".jpg", ".jpeg", ".bmp", ".gif"];

    private readonly MLContext _mlContext = new(seed: 42);
    private readonly object _syncLock = new();
    private ITransformer? _model;
    private PredictionEngine<ModelInput, ModelOutput>? _predictionEngine;
    private string[] _classLabels = [];

    public bool IsModelLoaded => _predictionEngine is not null;
    public string? LoadedModelPath { get; private set; }
    public IReadOnlyList<string> SupportedExtensions => DefaultExtensions;

    public void LoadModel(string modelPath)
    {
        if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
        {
            throw new ModelNotFoundException(
                modelPath ?? string.Empty,
                $"Model dosyasi bulunamadi: '{modelPath}'.");
        }

        try
        {
            lock (_syncLock)
            {
                using var stream = File.OpenRead(modelPath);
                var loadedModel = _mlContext.Model.Load(stream, out _);
                var engine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(loadedModel);
                var labels = ExtractClassLabels(engine.OutputSchema);

                _predictionEngine?.Dispose();
                _model = loadedModel;
                _predictionEngine = engine;
                _classLabels = labels;
                LoadedModelPath = Path.GetFullPath(modelPath);
            }
        }
        catch (ModelNotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ModelNotFoundException(
                modelPath,
                $"Model dosyasi yuklenemedi veya gecersiz: {ex.Message}",
                ex);
        }
    }

    public ImagePredictionResult Predict(string imagePath)
    {
        if (!IsModelLoaded)
        {
            throw new ModelNotFoundException(
                LoadedModelPath ?? string.Empty,
                "Tahmin yapilabilmesi icin once gecerli bir ML.NET modeli yuklenmelidir.");
        }

        ValidateImageFile(imagePath);

        var sw = Stopwatch.StartNew();
        ModelOutput output;
        string[] labels;

        lock (_syncLock)
        {
            if (_predictionEngine is null)
            {
                throw new ModelNotFoundException(
                    LoadedModelPath ?? string.Empty,
                    "Model motoru hazir degil.");
            }

            var fullPath = Path.GetFullPath(imagePath);
            var input = new ModelInput
            {
                ImagePath = fullPath,
                Label = string.Empty
            };

            output = _predictionEngine.Predict(input);
            labels = _classLabels;
        }

        sw.Stop();

        var scores = BuildOrderedScores(output.Score, labels, output.PredictedLabel);
        var topScore = scores.FirstOrDefault()?.Confidence ?? 0f;
        var predicted = string.IsNullOrWhiteSpace(output.PredictedLabel)
            ? (scores.FirstOrDefault()?.Label ?? "Bilinmiyor")
            : output.PredictedLabel;

        return new ImagePredictionResult
        {
            ImagePath = Path.GetFullPath(imagePath),
            PredictedLabel = predicted,
            Confidence = topScore,
            AllScores = scores,
            InferenceTime = sw.Elapsed
        };
    }

    public Task<BatchPredictionReport> PredictFolderAsync(
        string folderPath,
        bool includeSubdirectories = false,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (!IsModelLoaded)
        {
            throw new ModelNotFoundException(
                LoadedModelPath ?? string.Empty,
                "Toplu tahmin icin once gecerli bir ML.NET modeli yuklenmelidir.");
        }

        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
        {
            throw new DirectoryNotFoundException($"Secilen klasor bulunamadi: '{folderPath}'.");
        }

        var searchOption = includeSubdirectories
            ? SearchOption.AllDirectories
            : SearchOption.TopDirectoryOnly;

        return Task.Run(() =>
        {
            var files = Directory
                .EnumerateFiles(folderPath, "*.*", searchOption)
                .Where(f => DefaultExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var results = new List<ImagePredictionResult>(files.Count);
            var errors = new List<BatchPredictionError>();

            for (int i = 0; i < files.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var file = files[i];
                try
                {
                    results.Add(Predict(file));
                }
                catch (Exception ex)
                {
                    errors.Add(new BatchPredictionError(file, ex.Message));
                }

                int percent = (int)Math.Round((i + 1) * 100.0 / Math.Max(1, files.Count));
                progress?.Report(percent);
            }

            return new BatchPredictionReport
            {
                FolderPath = Path.GetFullPath(folderPath),
                Results = results,
                Errors = errors
            };
        }, cancellationToken);
    }

    private static void ValidateImageFile(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
        {
            throw new InvalidImageFileException(
                imagePath ?? string.Empty,
                $"Goruntu dosyasi bulunamadi: '{imagePath}'.");
        }

        var ext = Path.GetExtension(imagePath).ToLowerInvariant();
        if (!DefaultExtensions.Contains(ext))
        {
            throw new InvalidImageFileException(
                imagePath,
                $"Desteklenmeyen dosya uzantisi '{ext}'. Desteklenen formatlar: {string.Join(", ", DefaultExtensions)}");
        }

        try
        {
            using var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var img = Image.FromStream(fs, useEmbeddedColorManagement: false, validateImageData: true);
            if (img.Width <= 0 || img.Height <= 0)
            {
                throw new InvalidImageFileException(imagePath, "Goruntu boyutlari gecersiz.");
            }
        }
        catch (InvalidImageFileException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidImageFileException(
                imagePath,
                $"Goruntu dosyasi okunamadi veya bozuk: {ex.Message}",
                ex);
        }
    }

    private static string[] ExtractClassLabels(DataViewSchema schema)
    {
        var scoreColumn = schema.GetColumnOrNull("Score");
        if (scoreColumn.HasValue && scoreColumn.Value.HasSlotNames())
        {
            var slotNames = default(VBuffer<ReadOnlyMemory<char>>);
            scoreColumn.Value.GetSlotNames(ref slotNames);
            return slotNames.DenseValues().Select(v => v.ToString()).ToArray();
        }

        var labelKeyColumn = schema.GetColumnOrNull("LabelKey");
        if (labelKeyColumn.HasValue && labelKeyColumn.Value.HasKeyValues())
        {
            var keyValues = default(VBuffer<ReadOnlyMemory<char>>);
            labelKeyColumn.Value.GetKeyValues(ref keyValues);
            return keyValues.DenseValues().Select(v => v.ToString()).ToArray();
        }

        return [];
    }

    private static IReadOnlyList<ClassScore> BuildOrderedScores(
        float[]? rawScores,
        string[] labels,
        string predictedLabel)
    {
        if (rawScores is null || rawScores.Length == 0)
        {
            return [];
        }

        var list = new List<ClassScore>(rawScores.Length);
        for (int i = 0; i < rawScores.Length; i++)
        {
            string label = i < labels.Length && !string.IsNullOrWhiteSpace(labels[i])
                ? labels[i]
                : (i == 0 && !string.IsNullOrWhiteSpace(predictedLabel) ? predictedLabel : $"Sinif_{i + 1}");

            float prob = Math.Clamp(rawScores[i], 0f, 1f);
            list.Add(new ClassScore(label, prob));
        }

        return list.OrderByDescending(s => s.Confidence).ToList();
    }

    public void Dispose()
    {
        lock (_syncLock)
        {
            _predictionEngine?.Dispose();
            _predictionEngine = null;
            _model = null;
        }
    }

    private sealed class ModelInput
    {
        public string ImagePath { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    private sealed class ModelOutput
    {
        public string PredictedLabel { get; set; } = string.Empty;
        public float[] Score { get; set; } = [];
    }
}
