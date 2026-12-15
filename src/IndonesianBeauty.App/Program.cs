using Avalonia;
using Blitz.Net.Audio.OpenAL;
using IndonesianBeauty.UI;

namespace IndonesianBeauty.App;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], "--capture-screenshots", StringComparison.OrdinalIgnoreCase))
                IndonesianBeautyApp.ScreenshotCaptureDir = args[i + 1];
            else if (string.Equals(args[i], "--capture-marketing", StringComparison.OrdinalIgnoreCase))
                IndonesianBeautyApp.MarketingCaptureDir = args[i + 1];
            else if (string.Equals(args[i], "--capture-playstore", StringComparison.OrdinalIgnoreCase))
                IndonesianBeautyApp.PlayStoreCaptureDir = args[i + 1];
        }

        IndonesianBeautyApp.AudioOutputFactory = mixer => OpenALAudioOutput.CreateOrFallback(mixer);

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<IndonesianBeautyApp>()
            .UsePlatformDetect()
            .LogToTrace();
}
