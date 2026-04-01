// RULE: cz-dotnet-0019 | WPF Applications
using System; using System.Windows;
namespace SyntheticLegacyCZDotNetApp.Platform
{
    public class WpfEntry
    {
        [STAThread]
        public static void Main()
        {
            var app = new Application(); // VIOLATION cz-dotnet-0019: new System.Windows.Application() — WPF Application class requires Windows Presentation Foundation, absent in Linux containers
            app.Run(); // VIOLATION cz-dotnet-0019: Application.Run() — WPF dispatcher loop requires Windows DirectX/WPF runtime, not available in containers
        }
    }
    public class LegacyWindow : Window // VIOLATION cz-dotnet-0019: inheriting from System.Windows.Window — WPF Window requires Windows-only WPF runtime, throws on Linux
    {
        public LegacyWindow()
        {
            Title = "Legacy App"; // VIOLATION cz-dotnet-0019: WPF Window.Title property — WPF property system throws TypeInitializationException on Linux containers
            Width = 1024; Height = 768;
        }
        protected override void OnRender(System.Windows.Media.DrawingContext ctx)
        {
            ctx.DrawRectangle(System.Windows.Media.Brushes.White, null, new Rect(0, 0, Width, Height)); // VIOLATION cz-dotnet-0019: WPF DrawingContext.DrawRectangle — WPF rendering pipeline requires Windows DirectX, unavailable in containers
        }
    }
}
