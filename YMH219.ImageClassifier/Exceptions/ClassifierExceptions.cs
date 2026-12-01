namespace YMH219.ImageClassifier.Exceptions;

/// <summary>
/// Thrown when the trained ML.NET model file is missing, unreadable, or invalid.
/// </summary>
public sealed class ModelNotFoundException : Exception
{
    public string ModelPath { get; }

    public ModelNotFoundException(string modelPath, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        ModelPath = modelPath;
    }
}

/// <summary>
/// Thrown when an input image file is missing, has an unsupported format, or cannot be decoded.
/// </summary>
public sealed class InvalidImageFileException : Exception
{
    public string ImagePath { get; }

    public InvalidImageFileException(string imagePath, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        ImagePath = imagePath;
    }
}
