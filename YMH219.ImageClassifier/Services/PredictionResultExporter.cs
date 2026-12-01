using System.Globalization;
using System.Text;
using YMH219.ImageClassifier.Models;

namespace YMH219.ImageClassifier.Services;

/// <summary>
/// Exports classification results to CSV or plain-text report files.
/// </summary>
public interface IResultExporter
{
    void Export(string filePath, IEnumerable<ImagePredictionResult> results);
}

public sealed class PredictionResultExporter : IResultExporter
{
    public void Export(string filePath, IEnumerable<ImagePredictionResult> results)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(results);

        var items = results.ToList();
        var ext = Path.GetExtension(filePath).ToLowerInvariant();

        var sb = new StringBuilder();
        if (ext == ".csv")
        {
            sb.AppendLine("DosyaAdi;TamYol;TahminEdilenKategori;GuvenSkoruYuzde;SureMs;TumSkorlar");
            foreach (var r in items)
            {
                var all = string.Join(" | ", r.AllScores.Select(s => $"{s.Label}: {s.PercentageText}"));
                sb.AppendLine(string.Join(";",
                    EscapeCsv(r.FileName),
                    EscapeCsv(r.ImagePath),
                    EscapeCsv(r.PredictedLabel),
                    (r.Confidence * 100f).ToString("F2", CultureInfo.InvariantCulture),
                    r.InferenceTime.TotalMilliseconds.ToString("F1", CultureInfo.InvariantCulture),
                    EscapeCsv(all)));
            }
        }
        else
        {
            sb.AppendLine("=== YMH 219 ML.NET Goruntu Siniflandirma Raporu ===");
            sb.AppendLine($"Olusturma Tarihi: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Toplam Kayit: {items.Count}");
            sb.AppendLine(new string('-', 60));

            foreach (var r in items)
            {
                sb.AppendLine($"Dosya      : {r.FileName} ({r.ImagePath})");
                sb.AppendLine($"Tahmin     : {r.PredictedLabel} ({r.Confidence * 100f:F2}%)");
                sb.AppendLine($"Sure       : {r.InferenceTime.TotalMilliseconds:F1} ms");
                sb.AppendLine("Tum Skorlar: " + string.Join(", ", r.AllScores.Select(s => $"{s.Label}={s.PercentageText}")));
                sb.AppendLine(new string('-', 60));
            }
        }

        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
