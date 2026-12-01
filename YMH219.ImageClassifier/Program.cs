namespace YMH219.ImageClassifier;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Length >= 3 && args[0] == "--capture-screenshots")
        {
            CaptureScreenshots(args[1], args[2]);
            return;
        }

        Application.Run(new Form1());
    }

    private static void CaptureScreenshots(string sampleFolder, string outputDir)
    {
        Directory.CreateDirectory(outputDir);
        using var form = new Form1();
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-2000, -2000);
        form.Show();
        Application.DoEvents();

        var singleImage = Path.Combine(sampleFolder, "ornek_yildiz_1.png");
        if (File.Exists(singleImage))
        {
            form.ClassifySingleImage(singleImage);
            Application.DoEvents();
            SaveFormBitmap(form, Path.Combine(outputDir, "screenshot_single.png"));
        }

        form.ClassifyFolderAsync(sampleFolder).GetAwaiter().GetResult();
        Application.DoEvents();
        SaveFormBitmap(form, Path.Combine(outputDir, "screenshot_batch.png"));

        form.Close();
    }

    private static void SaveFormBitmap(Form form, string path)
    {
        using var bmp = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }
}
