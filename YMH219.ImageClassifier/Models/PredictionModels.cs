namespace YMH219.ImageClassifier.Models;

/// <summary>
/// Represents the confidence score for a single candidate category.
/// </summary>
public sealed record ClassScore(string Label, float Confidence)
{
    public string PercentageText => $"{Confidence * 100f:F2}%";
}

/// <summary>
/// Represents the classification output for a single image.
/// </summary>
public sealed class ImagePredictionResult
{
    public required string ImagePath { get; init; }
    public string FileName => Path.GetFileName(ImagePath);
    public required string PredictedLabel { get; init; }
    public required float Confidence { get; init; }
    public required IReadOnlyList<ClassScore> AllScores { get; init; }
    public required TimeSpan InferenceTime { get; init; }
}

/// <summary>
/// Represents a single file-level error encountered during batch folder prediction.
/// </summary>
public sealed record BatchPredictionError(string ImagePath, string ErrorMessage)
{
    public string FileName => Path.GetFileName(ImagePath);
}

/// <summary>
/// Aggregated results for a batch folder classification run.
/// </summary>
public sealed class BatchPredictionReport
{
    public required string FolderPath { get; init; }
    public required IReadOnlyList<ImagePredictionResult> Results { get; init; }
    public required IReadOnlyList<BatchPredictionError> Errors { get; init; }
}
