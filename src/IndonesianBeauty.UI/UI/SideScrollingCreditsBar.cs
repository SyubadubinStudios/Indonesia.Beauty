using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace IndonesianBeauty.UI.Theme;

/// <summary>
/// Smooth 60 FPS Avalonia Side-Scrolling Credit Ribbon crediting
/// "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios".
/// </summary>
public sealed class SideScrollingCreditsBar : Border
{
    private readonly Canvas _trackCanvas;
    private readonly TextBlock _copyA;
    private readonly TextBlock _copyB;
    private readonly DispatcherTimer _timer;
    private double _offsetX;
    private double _segmentWidth = 900;

    public event Action? Clicked;

    public SideScrollingCreditsBar()
    {
        Height = 32;
        Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#2B1A2E"), 0),
                new GradientStop(Color.Parse("#3D223D"), 0.5),
                new GradientStop(Color.Parse("#2B1A2E"), 1)
            }
        };
        BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright);
        BorderThickness = new Thickness(0, 1.5, 0, 0);
        ClipToBounds = true;
        Cursor = new Cursor(StandardCursorType.Hand);

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };

        var studioPill = new Border
        {
            Background = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            Padding = new Thickness(12, 0),
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    CoutureTheme.MakeIcon(CoutureTheme.IconSparkle, Color.Parse("#2B1A2E"), 12),
                    new TextBlock
                    {
                        Text = "SYUBADUBIN STUDIOS",
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 10.5,
                        FontWeight = FontWeight.Bold,
                        LetterSpacing = 1.3,
                        Foreground = CoutureTheme.B(Color.Parse("#2B1A2E")),
                        VerticalAlignment = VerticalAlignment.Center
                    }
                }
            }
        };
        Grid.SetColumn(studioPill, 0);

        _copyA = CreateRunText();
        _copyB = CreateRunText();
        _trackCanvas = new Canvas
        {
            ClipToBounds = true,
            VerticalAlignment = VerticalAlignment.Stretch,
            Children = { _copyA, _copyB }
        };
        Grid.SetColumn(_trackCanvas, 1);

        grid.Children.Add(studioPill);
        grid.Children.Add(_trackCanvas);
        Child = grid;

        SetText(indonesian: true);

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) => TickScroll();
        AttachedToVisualTree += (_, _) => _timer.Start();
        DetachedFromVisualTree += (_, _) => _timer.Stop();
        PointerPressed += (_, _) => Clicked?.Invoke();
    }

    public void SetText(bool indonesian)
    {
        string text = indonesian
            ? "   ✦   Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios   ✦   Indonesian Beauty — Cantik dengan Gayamu, Bersinar dengan Kreativitasmu!   ✦   Dibangun dengan .NET 10, Avalonia UI & Blitz.Net   ✦   Klik untuk membuka panggung kredit   "
            : "   ✦   Created by Ariana Mischa Fadhila from Syubadubin Studios   ✦   Indonesian Beauty — Dress Your Dreams, Shine Your Style!   ✦   Built with .NET 10, Avalonia UI & Blitz.Net   ✦   Click to open full credits stage   ";

        _copyA.Text = text;
        _copyB.Text = text;
        _copyA.Measure(Size.Infinity);
        _segmentWidth = Math.Max(640, _copyA.DesiredSize.Width + 24);
    }

    private void TickScroll()
    {
        _offsetX += 1.05;
        if (_offsetX >= _segmentWidth) _offsetX -= _segmentWidth;
        Canvas.SetLeft(_copyA, -_offsetX);
        Canvas.SetTop(_copyA, 7);
        Canvas.SetLeft(_copyB, _segmentWidth - _offsetX);
        Canvas.SetTop(_copyB, 7);
    }

    private static TextBlock CreateRunText() => new()
    {
        FontFamily = CoutureTheme.SansFont,
        FontSize = 12,
        FontWeight = FontWeight.Medium,
        Foreground = CoutureTheme.B(Color.Parse("#FCE9B8"))
    };
}
