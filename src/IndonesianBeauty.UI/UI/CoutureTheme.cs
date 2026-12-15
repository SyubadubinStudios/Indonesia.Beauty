using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace IndonesianBeauty.UI.Theme;

/// <summary>
/// Editorial Pastel Nusantara Couture Design System for Avalonia UI:
/// Plus Jakarta Sans + Playfair Display, warm ivory canvas, sakura rose accent, Nusantara gold trim,
/// Double-Bezel nested containers, Button-in-Button pills, custom vector icons (zero emojis).
/// </summary>
public static class CoutureTheme
{
    // --- Curated Palette (Warm Ivory + Sakura Rose + Nusantara Gold + Plum Espresso Ink) ---
    public static readonly Color CanvasBg = Color.Parse("#FFF8F4");
    public static readonly Color OuterBezelBg = Color.Parse("#F5E7EE");
    public static readonly Color OuterBezelBorder = Color.Parse("#EBD5E0");
    public static readonly Color SurfaceCard = Color.Parse("#FFFDFC");
    public static readonly Color SurfaceSoft = Color.Parse("#FDF2F7");
    public static readonly Color SurfaceGoldTint = Color.Parse("#FDF7EA");

    public static readonly Color AccentRose = Color.Parse("#D94B7C");
    public static readonly Color AccentRoseSoft = Color.Parse("#FBE6EE");
    public static readonly Color AccentRoseDark = Color.Parse("#B43361");
    public static readonly Color AccentGold = Color.Parse("#C99642");
    public static readonly Color AccentGoldBright = Color.Parse("#E6B95C");
    public static readonly Color AccentLavender = Color.Parse("#9A7AC6");
    public static readonly Color AccentMint = Color.Parse("#4EA38B");

    public static readonly Color InkPrimary = Color.Parse("#2B1C2E");
    public static readonly Color InkSecondary = Color.Parse("#6B556C");
    public static readonly Color InkMuted = Color.Parse("#98829A");
    public static readonly Color Hairline = Color.Parse("#EFE0E8");

    // --- Premium Typography (Indonesian Plus Jakarta Sans + Editorial Playfair Display) ---
    public static readonly FontFamily SansFont = new("avares://IndonesianBeauty.UI/Assets/Fonts#Plus Jakarta Sans");
    public static readonly FontFamily DisplayFont = new("avares://IndonesianBeauty.UI/Assets/Fonts#Playfair Display");

    public static readonly SplineEasing SmoothBezier = new(0.32, 0.72, 0.0, 1.0);

    public static SolidColorBrush B(Color c) => new(c);
    public static SolidColorBrush B(uint hex) => new(Color.FromRgb((byte)((hex >> 16) & 0xFF), (byte)((hex >> 8) & 0xFF), (byte)(hex & 0xFF)));

    public static BoxShadows AmbientCardShadow => new(new BoxShadow
    {
        OffsetX = 0,
        OffsetY = 12,
        Blur = 28,
        Spread = -6,
        Color = Color.FromArgb(26, 178, 76, 118)
    });

    public static BoxShadows FloatingIslandShadow => new(new BoxShadow
    {
        OffsetX = 0,
        OffsetY = 14,
        Blur = 32,
        Spread = -8,
        Color = Color.FromArgb(36, 128, 54, 92)
    });

    /// <summary>
    /// Double-Bezel nested card: outer blush-pearl shell + concentric inner elevated core.
    /// </summary>
    public static Border DoubleBezel(Control content, Thickness? innerPadding = null, double outerRadius = 24, Color? innerBg = null)
    {
        var inner = new Border
        {
            Background = B(innerBg ?? SurfaceCard),
            CornerRadius = new CornerRadius(Math.Max(8, outerRadius - 5)),
            Padding = innerPadding ?? new Thickness(18, 16),
            BorderBrush = B(Color.FromArgb(165, 255, 255, 255)),
            BorderThickness = new Thickness(1),
            Child = content
        };

        return new Border
        {
            Background = B(OuterBezelBg),
            BorderBrush = B(OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(outerRadius),
            Padding = new Thickness(5),
            BoxShadow = AmbientCardShadow,
            Child = inner
        };
    }

    public static Border EyebrowBadge(string text, Color? fg = null, Color? bg = null)
    {
        return new Border
        {
            Background = B(bg ?? AccentRoseSoft),
            BorderBrush = B(Color.FromArgb(65, 217, 75, 124)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(12, 4),
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = new TextBlock
            {
                Text = text.ToUpperInvariant(),
                FontFamily = SansFont,
                FontSize = 10,
                FontWeight = FontWeight.SemiBold,
                LetterSpacing = 1.6,
                Foreground = B(fg ?? AccentRoseDark)
            }
        };
    }

    public static TextBlock DisplayHeading(string text, double size = 26) => new()
    {
        Text = text,
        FontFamily = DisplayFont,
        FontSize = size,
        FontWeight = FontWeight.SemiBold,
        Foreground = B(InkPrimary),
        TextWrapping = TextWrapping.Wrap,
        LineHeight = size * 1.18
    };

    public static TextBlock SectionLabel(string text) => new()
    {
        Text = text.ToUpperInvariant(),
        FontFamily = SansFont,
        FontSize = 11,
        FontWeight = FontWeight.Bold,
        LetterSpacing = 1.4,
        Foreground = B(InkMuted),
        Margin = new Thickness(0, 6, 0, 6)
    };

    public static TextBlock BodyText(string text, double size = 13, Color? color = null) => new()
    {
        Text = text,
        FontFamily = SansFont,
        FontSize = size,
        FontWeight = FontWeight.Normal,
        Foreground = B(color ?? InkSecondary),
        TextWrapping = TextWrapping.Wrap,
        LineHeight = size * 1.45
    };

    /// <summary>
    /// Nested "Button-in-Button" primary pill CTA with trailing circular arrow badge.
    /// </summary>
    public static Button PrimaryPillButton(string label, Action onClick, string iconGeometry = IconArrowUpRight)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            VerticalAlignment = VerticalAlignment.Center
        };
        row.Children.Add(new TextBlock
        {
            Text = label,
            FontFamily = SansFont,
            FontSize = 13,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.White,
            VerticalAlignment = VerticalAlignment.Center
        });
        row.Children.Add(new Border
        {
            Width = 26,
            Height = 26,
            CornerRadius = new CornerRadius(999),
            Background = B(Color.FromArgb(52, 255, 255, 255)),
            Child = MakeIcon(iconGeometry, Colors.White, 12)
        });

        var btn = new Button
        {
            Content = row,
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#E35888"), 0),
                    new GradientStop(Color.Parse("#C93E70"), 1)
                }
            },
            BorderBrush = B(Color.FromArgb(80, 255, 255, 255)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(18, 7, 7, 7),
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand),
            Transitions =
            [
                new BrushTransition { Property = Button.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(220), Easing = SmoothBezier }
            ]
        };
        btn.Click += (_, _) => onClick();
        return btn;
    }

    public static Button SecondaryPillButton(string label, Action onClick, bool active = false)
    {
        var btn = new Button
        {
            Content = new TextBlock
            {
                Text = label,
                FontFamily = SansFont,
                FontSize = 12.5,
                FontWeight = active ? FontWeight.Bold : FontWeight.SemiBold,
                Foreground = B(active ? Colors.White : InkPrimary)
            },
            Background = B(active ? AccentRose : SurfaceCard),
            BorderBrush = B(active ? AccentRoseDark : OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(14, 7),
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
        };
        btn.Click += (_, _) => onClick();
        return btn;
    }

    public static Button GoldPillButton(string label, Action onClick)
    {
        var btn = new Button
        {
            Content = new TextBlock
            {
                Text = label,
                FontFamily = SansFont,
                FontSize = 12.5,
                FontWeight = FontWeight.Bold,
                Foreground = B(Color.Parse("#38230A"))
            },
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#F4D484"), 0),
                    new GradientStop(Color.Parse("#DDA94C"), 1)
                }
            },
            BorderBrush = B(AccentGold),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(15, 7),
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
        };
        btn.Click += (_, _) => onClick();
        return btn;
    }

    public static Button SwatchButton(uint hex, bool selected, Action onClick, double size = 30)
    {
        var inner = new Border
        {
            Width = size - 6,
            Height = size - 6,
            CornerRadius = new CornerRadius(999),
            Background = B(hex),
            BorderBrush = B(Color.FromArgb(70, 43, 28, 46)),
            BorderThickness = new Thickness(1)
        };

        var btn = new Button
        {
            Width = size,
            Height = size,
            Padding = new Thickness(2),
            CornerRadius = new CornerRadius(999),
            Background = B(selected ? AccentRose : Colors.Transparent),
            BorderBrush = B(selected ? AccentGold : OuterBezelBorder),
            BorderThickness = new Thickness(selected ? 2 : 1),
            Content = inner,
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
        };
        btn.Click += (_, _) => onClick();
        return btn;
    }

    public static PathIcon MakeIcon(string geometryData, Color color, double size = 15) => new()
    {
        Data = StreamGeometry.Parse(geometryData),
        Foreground = B(color),
        Width = size,
        Height = size,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center
    };

    public static Bitmap? LoadResourceBitmap(string relativeAssetPath)
    {
        try
        {
            var uri = new Uri($"avares://IndonesianBeauty.UI/Assets/{relativeAssetPath}");
            using var stream = AssetLoader.Open(uri);
            return new Bitmap(stream);
        }
        catch
        {
            return null;
        }
    }

    // --- Ultra-clean filled vector icon geometries (zero emojis, crisp in PathIcon!) ---
    public const string IconArrowUpRight = "M7 6H18V17H15.8V9.8L7.6 18L6 16.4L14.2 8.2H7V6Z";
    public const string IconSparkle = "M12 2L14.4 8.6L21 11L14.4 13.4L12 20L9.6 13.4L3 11L9.6 8.6Z";
    public const string IconCrown = "M3 18L5 8L9.5 12L12 6L14.5 12L19 8L21 18H3Z";
    public const string IconPalette = "M12 3C7 3 3 7 3 12C3 17 7 21 12 21C13.6 21 15 19.8 15 18.2C15 17.5 14.7 16.9 14.3 16.4C14 16 14.3 15.3 14.9 15.3H16.8C19.2 15.3 21 13.5 21 11.1C21 6.5 17 3 12 3Z";
    public const string IconCamera = "M9 4L7.2 6H4C2.9 6 2 6.9 2 8V18C2 19.1 2.9 20 4 20H20C21.1 20 22 19.1 22 18V8C22 6.9 21.1 6 20 6H16.8L15 4H9ZM12 9A4 4 0 1 1 12 17A4 4 0 1 1 12 9Z";
    public const string IconStar = "M12 2L15 8.6L22 9.3L16.8 14L18.3 21L12 17.4L5.7 21L7.2 14L2 9.3L9 8.6Z";
    public const string IconSound = "M3 9V15H7L12 20V4L7 9H3ZM16.5 12C16.5 10.2 15.5 8.7 14 8V16C15.5 15.3 16.5 13.8 16.5 12ZM14 3.2V5.3C16.9 6.2 19 8.8 19 12C19 15.2 16.9 17.8 14 18.7V20.8C18 19.9 21 16.3 21 12C21 7.7 18 4.1 14 3.2Z";
    public const string IconGlobe = "M12 2A10 10 0 1 0 12 22A10 10 0 1 0 12 2Z";
    public const string IconCoin = "M12 2A10 10 0 1 0 12 22A10 10 0 1 0 12 2ZM12 6A6 6 0 1 1 12 18A6 6 0 1 1 12 6Z";
    public const string IconGem = "M6 3H18L22 9L12 21L2 9L6 3Z";
    public const string IconCheck = "M9.2 16.6L4.8 12.2L3.4 13.6L9.2 19.4L21 7.6L19.6 6.2L9.2 16.6Z";
}
