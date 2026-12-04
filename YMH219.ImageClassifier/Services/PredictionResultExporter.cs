using System.Globalization;
using System.Text;
using System.Text.Json;
using YMH219.ImageClassifier.Models;

namespace YMH219.ImageClassifier.Services;

/// <summary>
/// Exports classification results to CSV, JSON, or plain-text report files.
/// </summary>
public interface IResultExporter
{
    void Export(string filePath, IEnumerable<ImagePredictionResult> results);
    void Export(string filePath, BatchPredictionReport report);
}

public sealed class PredictionResultExporter : IResultExporter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public void Export(string filePath, IEnumerable<ImagePredictionResult> results)
    {
        ArgumentNullException.ThrowIfNull(results);
        ExportCore(filePath, results.ToList(), []);
    }

    public void Export(string filePath, BatchPredictionReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        ExportCore(filePath, report.Results.ToList(), report.Errors.ToList());
    }

    private static void ExportCore(
        string filePath,
        List<ImagePredictionResult> items,
        List<BatchPredictionError> errors)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var ext = Path.GetExtension(filePath).ToLowerInvariant();

        if (ext == ".json")
        {
            var payload = new
            {
                OlusturmaTarihi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ToplamKayit = items.Count,
                HataliDosyaSayisi = errors.Count,
                Sonuclar = items.Select(r => new
                {
                    DosyaAdi = r.FileName,
                    TamYol = r.ImagePath,
                    TahminEdilenKategori = r.PredictedLabel,
                    GuvenSkoruYuzde = Math.Round(r.Confidence * 100f, 2),
                    SureMs = Math.Round(r.InferenceTime.TotalMilliseconds, 1),
                    TumSkorlar = r.AllScores.Select(s => new
                    {
                        s.Label,
                        GuvenYuzde = Math.Round(s.Confidence * 100f, 2)
                    })
                }),
                Hatalar = errors.Select(e => new
                {
                    DosyaAdi = e.FileName,
                    TamYol = e.ImagePath,
                    Hata = e.ErrorMessage
                })
            };

            var json = JsonSerializer.Serialize(payload, JsonOptions);
            File.WriteAllText(filePath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            return;
        }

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

            if (errors.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("HataliDosya;TamYol;HataMesaji");
                foreach (var err in errors)
                {
                    sb.AppendLine(string.Join(";",
                        EscapeCsv(err.FileName),
                        EscapeCsv(err.ImagePath),
                        EscapeCsv(err.ErrorMessage)));
                }
            }
        }
        else
        {
            sb.AppendLine("=== YMH 219 ML.NET Goruntu Siniflandirma Raporu ===");
            sb.AppendLine($"Olusturma Tarihi: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Toplam Kayit: {items.Count}");
            if (errors.Count > 0)
            {
                sb.AppendLine($"Hatali / Atlanan Dosya: {errors.Count}");
            }
            sb.AppendLine(new string('-', 60));

            foreach (var r in items)
            {
                sb.AppendLine($"Dosya      : {r.FileName} ({r.ImagePath})");
                sb.AppendLine($"Tahmin     : {r.PredictedLabel} ({r.Confidence * 100f:F2}%)");
                sb.AppendLine($"Sure       : {r.InferenceTime.TotalMilliseconds:F1} ms");
                sb.AppendLine("Tum Skorlar: " + string.Join(", ", r.AllScores.Select(s => $"{s.Label}={s.PercentageText}")));
                sb.AppendLine(new string('-', 60));
            }

            if (errors.Count > 0)
            {
                sb.AppendLine("Hata Detaylari:");
                foreach (var err in errors)
                {
                    sb.AppendLine($"- {err.FileName}: {err.ErrorMessage}");
                }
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
