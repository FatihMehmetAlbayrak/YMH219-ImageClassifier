using YMH219.ImageClassifier.Exceptions;
using YMH219.ImageClassifier.Services;

namespace YMH219.ImageClassifier.Tests;

public sealed class ClassifierServiceTests : IDisposable
{
    private readonly string _tempDir;

    public ClassifierServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"ymh219_tests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    private static string GetSolutionRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "YMH219-ImageClassifier.slnx")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new DirectoryNotFoundException("Solution root not found.");
    }

    [Fact]
    public void LoadModel_MissingFile_ThrowsModelNotFoundException()
    {
        using var service = new MlNetImageClassifierService();
        var missingPath = Path.Combine(_tempDir, "nonexistent.zip");

        Assert.Throws<ModelNotFoundException>(() => service.LoadModel(missingPath));
    }

    [Fact]
    public void Predict_WithoutLoadedModel_ThrowsModelNotFoundException()
    {
        using var service = new MlNetImageClassifierService();
        var samplePath = Path.Combine(GetSolutionRoot(), "SampleImages", "ornek_daire_1.png");

        Assert.Throws<ModelNotFoundException>(() => service.Predict(samplePath));
    }

    [Fact]
    public void Predict_UnsupportedOrCorruptFile_ThrowsInvalidImageFileException()
    {
        using var service = new MlNetImageClassifierService();
        var modelPath = Path.Combine(GetSolutionRoot(), "YMH219.ImageClassifier", "Assets", "image-classifier-model.zip");
        service.LoadModel(modelPath);

        var textFile = Path.Combine(_tempDir, "not_an_image.txt");
        File.WriteAllText(textFile, "hello");
        Assert.Throws<InvalidImageFileException>(() => service.Predict(textFile));

        var corruptPng = Path.Combine(_tempDir, "corrupt.png");
        File.WriteAllBytes(corruptPng, [1, 2, 3, 4, 5]);
        Assert.Throws<InvalidImageFileException>(() => service.Predict(corruptPng));
    }

    [Theory]
    [InlineData("ornek_daire_1.png", "Daire")]
    [InlineData("ornek_kare_1.png", "Kare")]
    [InlineData("ornek_ucgen_1.png", "Ucgen")]
    [InlineData("ornek_yildiz_1.png", "Yildiz")]
    public void Predict_ValidSampleImage_ReturnsExpectedCategoryAndAllScores(string fileName, string expectedLabel)
    {
        using var service = new MlNetImageClassifierService();
        var modelPath = Path.Combine(GetSolutionRoot(), "YMH219.ImageClassifier", "Assets", "image-classifier-model.zip");
        service.LoadModel(modelPath);

        var samplePath = Path.Combine(GetSolutionRoot(), "SampleImages", fileName);
        var result = service.Predict(samplePath);

        Assert.Equal(expectedLabel, result.PredictedLabel);
        Assert.InRange(result.Confidence, 0.25f, 1.0f);
        Assert.Equal(4, result.AllScores.Count);
    }

    [Fact]
    public async Task PredictFolderAsync_AndExport_ProducesValidCsvAndTxt()
    {
        using var service = new MlNetImageClassifierService();
        var root = GetSolutionRoot();
        var modelPath = Path.Combine(root, "YMH219.ImageClassifier", "Assets", "image-classifier-model.zip");
        service.LoadModel(modelPath);

        var sampleFolder = Path.Combine(root, "SampleImages");
        var report = await service.PredictFolderAsync(sampleFolder);

        Assert.Equal(12, report.Results.Count);
        Assert.Empty(report.Errors);

        var exporter = new PredictionResultExporter();
        var csvPath = Path.Combine(_tempDir, "results.csv");
        var jsonPath = Path.Combine(_tempDir, "results.json");
        var txtPath = Path.Combine(_tempDir, "results.txt");

        exporter.Export(csvPath, report.Results);
        exporter.Export(jsonPath, report.Results);
        exporter.Export(txtPath, report.Results);

        Assert.True(File.Exists(csvPath));
        Assert.True(File.Exists(jsonPath));
        Assert.True(File.Exists(txtPath));
        Assert.Contains("TahminEdilenKategori", File.ReadAllText(csvPath));
        Assert.Contains("\"TahminEdilenKategori\"", File.ReadAllText(jsonPath));
        Assert.Contains("ML.NET Goruntu Siniflandirma Raporu", File.ReadAllText(txtPath));
    }

    [Fact]
    public async Task PredictFolderAsync_EmptyFolder_ReturnsEmptyReport()
    {
        using var service = new MlNetImageClassifierService();
        var modelPath = Path.Combine(GetSolutionRoot(), "YMH219.ImageClassifier", "Assets", "image-classifier-model.zip");
        service.LoadModel(modelPath);

        var emptyDir = Path.Combine(_tempDir, "empty");
        Directory.CreateDirectory(emptyDir);

        var report = await service.PredictFolderAsync(emptyDir);

        Assert.Empty(report.Results);
        Assert.Empty(report.Errors);
    }

    [Fact]
    public async Task PredictFolderAsync_SubdirectoriesOption_ControlsNestedDiscovery()
    {
        using var service = new MlNetImageClassifierService();
        var root = GetSolutionRoot();
        var modelPath = Path.Combine(root, "YMH219.ImageClassifier", "Assets", "image-classifier-model.zip");
        service.LoadModel(modelPath);

        var parentDir = Path.Combine(_tempDir, "nested");
        var childDir = Path.Combine(parentDir, "sub");
        Directory.CreateDirectory(childDir);
        File.Copy(
            Path.Combine(root, "SampleImages", "ornek_daire_1.png"),
            Path.Combine(childDir, "nested_daire.png"));

        var topOnly = await service.PredictFolderAsync(parentDir, includeSubdirectories: false);
        var withSub = await service.PredictFolderAsync(parentDir, includeSubdirectories: true);

        Assert.Empty(topOnly.Results);
        Assert.Single(withSub.Results);
        Assert.Equal("Daire", withSub.Results[0].PredictedLabel);
    }

    [Fact]
    public async Task PredictFolderAsync_MixedValidAndCorrupt_CollectsErrorsWithoutFailing()
    {
        using var service = new MlNetImageClassifierService();
        var root = GetSolutionRoot();
        var modelPath = Path.Combine(root, "YMH219.ImageClassifier", "Assets", "image-classifier-model.zip");
        service.LoadModel(modelPath);

        var mixedDir = Path.Combine(_tempDir, "mixed");
        Directory.CreateDirectory(mixedDir);
        File.Copy(
            Path.Combine(root, "SampleImages", "ornek_kare_1.png"),
            Path.Combine(mixedDir, "valid_kare.png"));
        File.WriteAllBytes(Path.Combine(mixedDir, "broken.png"), [0, 1, 2, 3]);

        var report = await service.PredictFolderAsync(mixedDir);

        Assert.Single(report.Results);
        Assert.Single(report.Errors);
        Assert.Equal("broken.png", report.Errors[0].FileName);

        var exporter = new PredictionResultExporter();
        var reportTxt = Path.Combine(_tempDir, "batch_with_errors.txt");
        exporter.Export(reportTxt, report);
        var txtContent = File.ReadAllText(reportTxt);
        Assert.Contains("Hatali / Atlanan Dosya: 1", txtContent);
        Assert.Contains("broken.png", txtContent);
    }

    [Fact]
    public async Task PredictFolderAsync_WhenCancelled_ThrowsOperationCanceledException()
    {
        using var service = new MlNetImageClassifierService();
        var root = GetSolutionRoot();
        var modelPath = Path.Combine(root, "YMH219.ImageClassifier", "Assets", "image-classifier-model.zip");
        service.LoadModel(modelPath);

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            service.PredictFolderAsync(Path.Combine(root, "SampleImages"), cancellationToken: cts.Token));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}
