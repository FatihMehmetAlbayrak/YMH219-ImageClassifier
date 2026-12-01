using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace YMH219.ImageClassifier.Trainer;

/// <summary>
/// Generates a synthetic, labeled geometric-shape image dataset for training and evaluation.
/// </summary>
public static class DatasetGenerator
{
    public static readonly string[] Categories = ["Daire", "Kare", "Ucgen", "Yildiz"];

    private static readonly Color[] ForegroundPalette =
    [
        Color.FromArgb(220, 53, 69),
        Color.FromArgb(13, 110, 253),
        Color.FromArgb(25, 135, 84),
        Color.FromArgb(255, 140, 0),
        Color.FromArgb(111, 66, 193),
        Color.FromArgb(13, 148, 136),
        Color.FromArgb(33, 37, 41)
    ];

    private static readonly Color[] BackgroundPalette =
    [
        Color.FromArgb(248, 249, 250),
        Color.FromArgb(240, 244, 248),
        Color.FromArgb(254, 249, 239),
        Color.FromArgb(243, 244, 246),
        Color.FromArgb(236, 253, 245)
    ];

    public static void GenerateDataset(string outputRoot, int imagesPerCategory, int seed = 42)
    {
        var rng = new Random(seed);
        Directory.CreateDirectory(outputRoot);

        foreach (var category in Categories)
        {
            var catDir = Path.Combine(outputRoot, category);
            Directory.CreateDirectory(catDir);

            for (int i = 0; i < imagesPerCategory; i++)
            {
                var filePath = Path.Combine(catDir, $"{category.ToLowerInvariant()}_{i + 1:D3}.png");
                CreateShapeImage(category, filePath, rng);
            }
        }
    }

    public static void GenerateSampleFolder(string sampleRoot, int imagesPerCategory = 3, int seed = 2026)
    {
        var rng = new Random(seed);
        Directory.CreateDirectory(sampleRoot);

        foreach (var category in Categories)
        {
            for (int i = 0; i < imagesPerCategory; i++)
            {
                var filePath = Path.Combine(sampleRoot, $"ornek_{category.ToLowerInvariant()}_{i + 1}.png");
                CreateShapeImage(category, filePath, rng);
            }
        }
    }

    private static void CreateShapeImage(string category, string filePath, Random rng)
    {
        const int size = 128;
        using var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var bg = BackgroundPalette[rng.Next(BackgroundPalette.Length)];
        g.Clear(bg);

        var fg = ForegroundPalette[rng.Next(ForegroundPalette.Length)];
        using var brush = new SolidBrush(fg);
        using var pen = new Pen(fg, rng.Next(4, 8));
        bool filled = rng.NextDouble() > 0.25;

        float radius = rng.Next(28, 44);
        float cx = size / 2f + rng.Next(-6, 7);
        float cy = size / 2f + rng.Next(-6, 7);

        switch (category)
        {
            case "Daire":
                if (filled)
                    g.FillEllipse(brush, cx - radius, cy - radius, radius * 2, radius * 2);
                else
                    g.DrawEllipse(pen, cx - radius, cy - radius, radius * 2, radius * 2);
                break;

            case "Kare":
                float side = radius * 1.7f;
                float angle = rng.Next(-12, 13);
                g.TranslateTransform(cx, cy);
                g.RotateTransform(angle);
                if (filled)
                    g.FillRectangle(brush, -side / 2f, -side / 2f, side, side);
                else
                    g.DrawRectangle(pen, -side / 2f, -side / 2f, side, side);
                g.ResetTransform();
                break;

            case "Ucgen":
                var triPoints = new PointF[]
                {
                    new(cx, cy - radius),
                    new(cx - radius * 0.95f, cy + radius * 0.8f),
                    new(cx + radius * 0.95f, cy + radius * 0.8f)
                };
                if (filled)
                    g.FillPolygon(brush, triPoints);
                else
                    g.DrawPolygon(pen, triPoints);
                break;

            case "Yildiz":
                var starPoints = CreateStarPoints(cx, cy, radius, radius * 0.42f, 5);
                if (filled)
                    g.FillPolygon(brush, starPoints);
                else
                    g.DrawPolygon(pen, starPoints);
                break;
        }

        bmp.Save(filePath, ImageFormat.Png);
    }

    private static PointF[] CreateStarPoints(float cx, float cy, float outerRadius, float innerRadius, int numPoints)
    {
        var pts = new PointF[numPoints * 2];
        double angleStep = Math.PI / numPoints;
        double startAngle = -Math.PI / 2;

        for (int i = 0; i < pts.Length; i++)
        {
            double r = (i % 2 == 0) ? outerRadius : innerRadius;
            double a = startAngle + i * angleStep;
            pts[i] = new PointF(
                cx + (float)(Math.Cos(a) * r),
                cy + (float)(Math.Sin(a) * r));
        }

        return pts;
    }
}
