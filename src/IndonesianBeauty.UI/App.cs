using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Blitz.Net.Audio;
using IndonesianBeauty.UI.Theme;

namespace IndonesianBeauty.UI;

public sealed class IndonesianBeautyApp : Application
{
    public static Func<AudioMixer, IAudioOutput?>? AudioOutputFactory { get; set; }
    public static string? ScreenshotCaptureDir { get; set; }
    public static string? MarketingCaptureDir { get; set; }
    public static string? PlayStoreCaptureDir { get; set; }

    public override void Initialize()
    {
        RequestedThemeVariant = ThemeVariant.Light;
        Styles.Add(new FluentTheme());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (!string.IsNullOrWhiteSpace(MarketingCaptureDir))
            {
                MarketingCardRenderer.GenerateAll(Directory.GetCurrentDirectory(), MarketingCaptureDir!);
                Dispatcher.UIThread.Post(() => desktop.Shutdown());
                return;
            }
            if (!string.IsNullOrWhiteSpace(PlayStoreCaptureDir))
            {
                MarketingCardRenderer.GeneratePlayStoreGraphics(Directory.GetCurrentDirectory(), PlayStoreCaptureDir!);
                Dispatcher.UIThread.Post(() => desktop.Shutdown());
                return;
            }

            var studio = new MainStudioView(AudioOutputFactory, silentAudio: !string.IsNullOrWhiteSpace(ScreenshotCaptureDir));
            var win = new Window
            {
                Title = "Indonesian Beauty — Syubadubin Studios",
                Width = 1440,
                Height = 880,
                MinWidth = 1080,
                MinHeight = 680,
                Background = CoutureTheme.B(CoutureTheme.CanvasBg),
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = studio
            };

            var emblemBmp = CoutureTheme.LoadResourceBitmap("Art/app-emblem.png");
            if (emblemBmp is not null)
            {
                try
                {
                    using var ms = new MemoryStream();
                    emblemBmp.Save(ms);
                    ms.Position = 0;
                    win.Icon = new WindowIcon(ms);
                }
                catch { /* optional */ }
            }

            win.Closed += (_, _) => studio.Dispose();
            if (!string.IsNullOrWhiteSpace(ScreenshotCaptureDir))
            {
                win.Opened += async (_, _) =>
                {
                    await studio.CaptureScreenshotsAsync(ScreenshotCaptureDir!, win);
                    win.Close();
                };
            }

            desktop.MainWindow = win;
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            singleView.MainView = new MainStudioView(AudioOutputFactory, silentAudio: false);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
