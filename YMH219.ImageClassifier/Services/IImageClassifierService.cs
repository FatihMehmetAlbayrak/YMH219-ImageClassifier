using YMH219.ImageClassifier.Models;

namespace YMH219.ImageClassifier.Services;

/// <summary>
/// Defines image classification operations for single images and folders.
/// </summary>
public interface IImageClassifierService : IDisposable
{
    bool IsModelLoaded { get; }
    string? LoadedModelPath { get; }
    IReadOnlyList<string> SupportedExtensions { get; }

    void LoadModel(string modelPath);
    ImagePredictionResult Predict(string imagePath);
    Task<BatchPredictionReport> PredictFolderAsync(
        string folderPath,
        bool includeSubdirectories = false,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default);
}
