// RULE: cz-dotnet-0017 | System.Drawing on Linux
using System; using System.Drawing; using System.Drawing.Imaging;
namespace SyntheticLegacyCZDotNetApp.Platform
{
    public class SystemDrawingUsage
    {
        public byte[] ResizeImage(string inputPath, int w, int h)
        {
            using Bitmap bmp = new Bitmap(inputPath); // VIOLATION cz-dotnet-0017: new Bitmap(path) — System.Drawing.Bitmap requires GDI+ which is not available by default in Linux containers
            using Bitmap resized = new Bitmap(bmp, new Size(w, h)); // VIOLATION cz-dotnet-0017: new Bitmap(Bitmap, Size) — GDI+ resize operation fails in Linux containers without libgdiplus installed
            using var ms = new System.IO.MemoryStream();
            resized.Save(ms, ImageFormat.Jpeg); // VIOLATION cz-dotnet-0017: Bitmap.Save with ImageFormat — System.Drawing image encoding throws TypeInitializationException on Linux without libgdiplus
            return ms.ToArray();
        }
        public byte[] GenerateChart(string title)
        {
            using Graphics g = Graphics.FromImage(new Bitmap(800, 600)); // VIOLATION cz-dotnet-0017: Graphics.FromImage — GDI+ Graphics context creation fails in headless Linux containers
            g.Clear(Color.White); // VIOLATION cz-dotnet-0017: Graphics.Clear — GDI+ drawing operation throws on Linux containers without libgdiplus native dependency
            using var ms = new System.IO.MemoryStream();
            return ms.ToArray();
        }
        public Color ParseColor(string hex) { return ColorTranslator.FromHtml(hex); } // VIOLATION cz-dotnet-0017: ColorTranslator.FromHtml — System.Drawing color utilities depend on GDI+ initialisation that fails on Linux containers
    }
}
