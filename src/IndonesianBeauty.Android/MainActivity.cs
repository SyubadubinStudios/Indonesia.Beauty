using Android.App;
using Android.Content.PM;
using Android.OS;
using Avalonia;
using Avalonia.Android;
using Blitz.Net.Android;
using IndonesianBeauty.UI;

namespace IndonesianBeauty.Android;

[Activity(
    Label = "Indonesian Beauty",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/app_icon",
    MainLauncher = true,
    ScreenOrientation = ScreenOrientation.SensorLandscape,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public sealed class MainActivity : AvaloniaMainActivity<IndonesianBeautyApp>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        IndonesianBeautyApp.AudioOutputFactory = mixer =>
        {
            var output = new AndroidAudioOutput();
            output.Start(mixer);
            return output;
        };
        return base.CustomizeAppBuilder(builder);
    }

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window?.AddFlags(global::Android.Views.WindowManagerFlags.KeepScreenOn);
    }
}
