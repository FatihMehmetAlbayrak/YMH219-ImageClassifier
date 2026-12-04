using Microsoft.ML;
using YMH219.ImageClassifier.Trainer;

var sw = System.Diagnostics.Stopwatch.StartNew();

var solutionRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
if (!File.Exists(Path.Combine(solutionRoot, "YMH219-ImageClassifier.slnx")))
{
    solutionRoot = Directory.GetCurrentDirectory();
}

int imagesPerCategory = GetIntArg(args, "--images-per-category", 200);
var datasetDir = GetStringArg(args, "--dataset-dir", Path.Combine(solutionRoot, "Dataset"));
var sampleDir = Path.Combine(solutionRoot, "SampleImages");
var assetsDir = Path.Combine(solutionRoot, "YMH219.ImageClassifier", "Assets");
Directory.CreateDirectory(assetsDir);
var modelOutputPath = GetStringArg(args, "--output-model", Path.Combine(assetsDir, "image-classifier-model.zip"));

Console.WriteLine($"1/4 Sentetik goruntu veri seti olusturuluyor (kategori basina {imagesPerCategory} goruntu)...");
DatasetGenerator.GenerateDataset(datasetDir, imagesPerCategory: imagesPerCategory, seed: 42);
DatasetGenerator.GenerateSampleFolder(sampleDir, imagesPerCategory: 3, seed: 2026);

var records = Directory
    .GetFiles(datasetDir, "*.png", SearchOption.AllDirectories)
    .Select(file => new ImageInputRecord
    {
        ImagePath = Path.GetRelativePath(datasetDir, file),
        Label = Path.GetFileName(Path.GetDirectoryName(file)!)
    })
    .ToList();

Console.WriteLine($"Toplam {records.Count} goruntu yuklendi ({DatasetGenerator.Categories.Length} kategori).");

var mlContext = new MLContext(seed: 42);
var fullData = mlContext.Data.LoadFromEnumerable(records);
var split = mlContext.Data.TrainTestSplit(fullData, testFraction: 0.2, seed: 42);

Console.WriteLine("2/4 ML.NET egitim pipeline'i hazirlaniyor...");
var pipeline = mlContext.Transforms.Conversion
    .MapValueToKey(outputColumnName: "LabelKey", inputColumnName: nameof(ImageInputRecord.Label))
    .Append(mlContext.Transforms.LoadImages(
        outputColumnName: "Image",
        imageFolder: datasetDir,
        inputColumnName: nameof(ImageInputRecord.ImagePath)))
    .Append(mlContext.Transforms.ResizeImages(
        outputColumnName: "ResizedImage",
        imageWidth: 32,
        imageHeight: 32,
        inputColumnName: "Image"))
    .Append(mlContext.Transforms.ExtractPixels(
        outputColumnName: "Features",
        inputColumnName: "ResizedImage",
        interleavePixelColors: false,
        offsetImage: 0f,
        scaleImage: 1f / 255f))
    .Append(mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
        labelColumnName: "LabelKey",
        featureColumnName: "Features",
        l2Regularization: 0.05f))
    .Append(mlContext.Transforms.Conversion.MapKeyToValue(
        outputColumnName: "PredictedLabel",
        inputColumnName: "PredictedLabel"));

Console.WriteLine("3/4 Model egitiliyor (CPU)...");
var model = pipeline.Fit(split.TrainSet);

var predictions = model.Transform(split.TestSet);
var metrics = mlContext.MulticlassClassification.Evaluate(
    predictions,
    labelColumnName: "LabelKey",
    scoreColumnName: "Score",
    predictedLabelColumnName: "PredictedLabel");

Console.WriteLine($"Dogrulama Sonuclari -> MicroAccuracy: {metrics.MicroAccuracy:P2}, MacroAccuracy: {metrics.MacroAccuracy:P2}, LogLoss: {metrics.LogLoss:F4}");
Console.WriteLine("Karmasiklik Matrisi (Confusion Matrix):");
Console.WriteLine(metrics.ConfusionMatrix.GetFormattedConfusionTable());

Console.WriteLine("4/4 Tum veri setiyle final model kaydediliyor...");
var finalModel = pipeline.Fit(fullData);
var outputDir = Path.GetDirectoryName(Path.GetFullPath(modelOutputPath));
if (!string.IsNullOrEmpty(outputDir))
{
    Directory.CreateDirectory(outputDir);
}
mlContext.Model.Save(finalModel, fullData.Schema, modelOutputPath);

sw.Stop();
Console.WriteLine($"Model basariyla kaydedildi: {modelOutputPath} ({sw.Elapsed.TotalSeconds:F2} sn)");

static string GetStringArg(string[] args, string name, string defaultValue)
{
    for (int i = 0; i < args.Length - 1; i++)
    {
        if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
        {
            return args[i + 1];
        }
    }
    return defaultValue;
}

static int GetIntArg(string[] args, string name, int defaultValue)
{
    var val = GetStringArg(args, name, string.Empty);
    return int.TryParse(val, out int parsed) && parsed > 0 ? parsed : defaultValue;
}

public sealed class ImageInputRecord
{
    public string ImagePath { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}
