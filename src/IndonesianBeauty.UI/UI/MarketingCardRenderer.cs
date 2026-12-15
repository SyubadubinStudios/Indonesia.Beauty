using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace IndonesianBeauty.UI.Theme;

/// <summary>
/// Renders high-resolution, agency-grade social media marketing visuals (Instagram 4:5 carousel,
/// Story/Reels/TikTok 9:16 vertical poster, YouTube/X/LinkedIn 16:9 press banner) combining
/// Rodin MCP GPT Image Flare key visuals with REAL live-captured in-game screenshots and crisp bilingual captions.
/// </summary>
public static class MarketingCardRenderer
{
    public static void GenerateAll(string workspaceRoot, string outputDir)
    {
        Directory.CreateDirectory(outputDir);
        string rawArtDir = Path.Combine(workspaceRoot, "docs", "marketing", "art-raw");
        string shotDir = Path.Combine(workspaceRoot, "docs", "screenshots");
        string appArtDir = Path.Combine(workspaceRoot, "src", "IndonesianBeauty.UI", "Assets", "Art");

        Bitmap? Load(string path) => File.Exists(path) ? new Bitmap(path) : null;

        using var emblem = Load(Path.Combine(appArtDir, "app-emblem.png"));
        using var trioArt = Load(Path.Combine(rawArtDir, "keyart-trio-square.png"));
        using var verticalArt = Load(Path.Combine(rawArtDir, "keyart-runway-vertical.png"));
        using var wideArt = Load(Path.Combine(rawArtDir, "keyart-banner-wide.png"));
        using var makeupBatikArt = Load(Path.Combine(rawArtDir, "keyart-makeup-batik-square.png"));
        using var heroBoutique = Load(Path.Combine(appArtDir, "hero-boutique.png"));

        using var shotHomeId = Load(Path.Combine(shotDir, "01-home-hub-id.png"));
        using var shotMakeup = Load(Path.Combine(shotDir, "03-makeup-studio.png"));
        using var shotDressUp = Load(Path.Combine(shotDir, "04-dressup-ai-stylist.png"));
        using var shotBatik = Load(Path.Combine(shotDir, "05-batik-canting-lab.png"));
        using var shotNusantara = Load(Path.Combine(shotDir, "06-nusantara-journey.png"));
        using var shotRunway = Load(Path.Combine(shotDir, "07-runway-contest.png"));
        using var shotBoutique = Load(Path.Combine(shotDir, "08-dream-boutique.png"));
        using var shotNail = Load(Path.Combine(shotDir, "09-nail-art-minigame.png"));
        using var shotMagazine = Load(Path.Combine(shotDir, "10-magazine-photo-studio.png"));

        RenderCard(BuildSlide1LaunchCover(trioArt, emblem), 1080, 1350, Path.Combine(outputDir, "01-ig-launch-cover-1080x1350.png"));
        RenderCard(BuildSlide2InGameHome(heroBoutique, shotHomeId, emblem), 1080, 1350, Path.Combine(outputDir, "02-carousel-ingame-home-1080x1350.png"));
        RenderCard(BuildSlide3MakeupDressUp(makeupBatikArt, shotMakeup, shotDressUp, emblem), 1080, 1350, Path.Combine(outputDir, "03-carousel-ingame-makeup-dressup-1080x1350.png"));
        RenderCard(BuildSlide4BatikNusantara(makeupBatikArt, shotBatik, shotNusantara, emblem), 1080, 1350, Path.Combine(outputDir, "04-carousel-ingame-batik-nusantara-1080x1350.png"));
        RenderCard(BuildSlide5RunwayMagazine(heroBoutique, shotRunway, shotMagazine, emblem), 1080, 1350, Path.Combine(outputDir, "05-carousel-ingame-runway-magazine-1080x1350.png"));
        RenderCard(BuildSlide6BoutiqueMiniGames(heroBoutique, shotBoutique, shotNail, emblem), 1080, 1350, Path.Combine(outputDir, "06-carousel-ingame-boutique-minigames-1080x1350.png"));
        RenderCard(BuildStoryVerticalPromo(verticalArt, shotMagazine, emblem), 1080, 1920, Path.Combine(outputDir, "07-story-reels-vertical-1080x1920.png"));
        RenderCard(BuildWideBannerPressSheet(wideArt, shotMakeup, shotBatik, shotRunway, shotMagazine, emblem), 1920, 1080, Path.Combine(outputDir, "08-youtube-x-banner-1920x1080.png"));
        RenderCard(BuildSquareArtSpotlight(makeupBatikArt, emblem), 1080, 1080, Path.Combine(outputDir, "09-ig-square-makeup-batik-art-1080x1080.png"));
    }

    public static void GeneratePlayStoreGraphics(string workspaceRoot, string outputDir)
    {
        Directory.CreateDirectory(outputDir);
        string rawArtDir = Path.Combine(workspaceRoot, "docs", "marketing", "art-raw");
        string appArtDir = Path.Combine(workspaceRoot, "src", "IndonesianBeauty.UI", "Assets", "Art");
        string rodinSrc = Path.Combine(workspaceRoot, "assets-src", "rodin");

        Bitmap? Load(string path) => File.Exists(path) ? new Bitmap(path) : null;
        using var emblemHi = Load(Path.Combine(rodinSrc, "app-emblem.png")) ?? Load(Path.Combine(appArtDir, "app-emblem.png"));
        using var wideArt = Load(Path.Combine(rawArtDir, "keyart-banner-wide.png"));
        using var trioArt = Load(Path.Combine(rawArtDir, "keyart-trio-square.png"));

        // 1. Google Play Store 512x512 Hi-Res App Icon (rounded pastel jewel card + emblem)
        var iconGrid = new Grid
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#FFF4F7"), 0),
                    new GradientStop(Color.Parse("#FAD6E5"), 0.55),
                    new GradientStop(Color.Parse("#F5DFBA"), 1)
                }
            }
        };
        if (emblemHi is not null)
        {
            iconGrid.Children.Add(new Image
            {
                Source = emblemHi,
                Width = 448,
                Height = 448,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            });
        }
        RenderCard(iconGrid, 512, 512, Path.Combine(outputDir, "app-icon-512x512.png"));

        // 2. Google Play Store Feature Graphic (1024x500 exact required dimensions!)
        var fg = new Grid { Background = CoutureTheme.B(CoutureTheme.CanvasBg) };
        if (wideArt is not null)
            fg.Children.Add(new Image { Source = wideArt, Stretch = Stretch.UniformToFill });
        fg.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.35, 0.5, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.68, 0.5, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(0, 255, 248, 244), 0),
                    new GradientStop(Color.FromArgb(232, 255, 248, 244), 0.72),
                    new GradientStop(Color.FromArgb(248, 255, 248, 244), 1)
                }
            }
        });

        var rightText = new StackPanel
        {
            Width = 540,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 38, 0),
            Spacing = 12
        };
        rightText.Children.Add(CoutureTheme.EyebrowBadge("SYUBADUBIN STUDIOS  ·  ARIANA MISCHA FADHILA", Color.Parse("#6E4810"), Color.Parse("#FAECC8")));
        rightText.Children.Add(new TextBlock
        {
            Text = "Indonesian Beauty",
            FontFamily = CoutureTheme.DisplayFont,
            FontSize = 56,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
        });
        rightText.Children.Add(new TextBlock
        {
            Text = "Dress Your Dreams, Shine Your Style!",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 20,
            FontWeight = FontWeight.Bold,
            Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark)
        });
        rightText.Children.Add(new TextBlock
        {
            Text = "12 Nusantara Models · Interactive Makeup · Wearable Batik Lab · 19 Provinces · Kid-Friendly Creative Runway",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 14.5,
            Foreground = CoutureTheme.B(CoutureTheme.InkSecondary),
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 21
        });
        var badges = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 4, 0, 0) };
        foreach (string b in new[] { "Ages 6–15", "Offline Safe", "ID & EN" })
            badges.Children.Add(MakeMarketingChip(b));
        rightText.Children.Add(badges);

        fg.Children.Add(rightText);
        RenderCard(fg, 1024, 500, Path.Combine(outputDir, "feature-graphic-1024x500.png"));

        // 3. Google Play TV / Store Promo Banner (1280x720)
        var tv = new Grid { Background = CoutureTheme.B(CoutureTheme.CanvasBg) };
        if (trioArt is not null)
            tv.Children.Add(new Image { Source = trioArt, Stretch = Stretch.UniformToFill });
        tv.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.52, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(0, 43, 26, 46), 0),
                    new GradientStop(Color.FromArgb(235, 43, 26, 46), 0.86)
                }
            }
        });
        var tvBot = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Bottom,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(40, 0, 40, 32),
            Spacing = 6
        };
        tvBot.Children.Add(new TextBlock
        {
            Text = "Indonesian Beauty",
            FontFamily = CoutureTheme.DisplayFont,
            FontSize = 68,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center
        });
        tvBot.Children.Add(new TextBlock
        {
            Text = "Cantik dengan Gayamu, Bersinar dengan Kreativitasmu!  ·  Syubadubin Studios",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 20,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(Color.Parse("#FCE9B8")),
            HorizontalAlignment = HorizontalAlignment.Center
        });
        tv.Children.Add(tvBot);
        RenderCard(tv, 1280, 720, Path.Combine(outputDir, "promo-banner-1280x720.png"));
    }

    private static void RenderCard(Control root, int width, int height, string outputPath)
    {
        root.Width = width;
        root.Height = height;
        root.Measure(new Size(width, height));
        root.Arrange(new Rect(0, 0, width, height));

        using var rtb = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        rtb.Render(root);
        rtb.Save(outputPath);
        Console.WriteLine($"[Marketing] Rendered {outputPath}");
    }

    // ------------------------------------------------------------------ Slide 1: Launch Hero Poster (1080x1350)

    private static Control BuildSlide1LaunchCover(Bitmap? trioArt, Bitmap? emblem)
    {
        var grid = new Grid { Background = CoutureTheme.B(CoutureTheme.CanvasBg) };

        if (trioArt is not null)
        {
            grid.Children.Add(new Image
            {
                Source = trioArt,
                Stretch = Stretch.UniformToFill,
                VerticalAlignment = VerticalAlignment.Top,
                Height = 960
            });
        }

        // Seamless warm ivory-blush editorial fade into bottom typography stage
        grid.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.48, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 0.80, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(0, 255, 248, 244), 0),
                    new GradientStop(Color.FromArgb(228, 255, 248, 244), 0.65),
                    new GradientStop(Color.Parse("#FFF8F4"), 1)
                }
            }
        });

        // Top floating Syubadubin Studio pill
        var topPill = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 36, 0, 0),
            Background = CoutureTheme.B(Color.FromArgb(236, 255, 253, 251)),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1.5),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(20, 10),
            BoxShadow = CoutureTheme.FloatingIslandShadow,
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    emblem is not null ? new Image { Source = emblem, Width = 34, Height = 34 } : new Border(),
                    new TextBlock
                    {
                        Text = "SYUBADUBIN STUDIOS  ·  NEW 2D FASHION GAME",
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 15,
                        FontWeight = FontWeight.Bold,
                        LetterSpacing = 2.0,
                        Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
                        VerticalAlignment = VerticalAlignment.Center
                    }
                }
            }
        };
        grid.Children.Add(topPill);

        // Bottom Editorial Luxury Card
        var bottomStack = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(56, 0, 56, 52),
            Spacing = 16
        };

        bottomStack.Children.Add(new TextBlock
        {
            Text = "Indonesian Beauty",
            FontFamily = CoutureTheme.DisplayFont,
            FontSize = 84,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
            HorizontalAlignment = HorizontalAlignment.Center
        });
        bottomStack.Children.Add(new TextBlock
        {
            Text = "Cantik dengan Gayamu, Bersinar dengan Kreativitasmu!",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 24,
            FontWeight = FontWeight.Bold,
            Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark),
            HorizontalAlignment = HorizontalAlignment.Center
        });
        bottomStack.Children.Add(new TextBlock
        {
            Text = "Dress Your Dreams, Shine Your Style!  ·  Game Fashion, Makeup & Batik Nusantara Ramah Anak",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 18,
            FontWeight = FontWeight.Medium,
            Foreground = CoutureTheme.B(CoutureTheme.InkSecondary),
            HorizontalAlignment = HorizontalAlignment.Center
        });

        var chips = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 6, 0, 4)
        };
        foreach (string c in new[] { "12 Model Nusantara", "Kuas Makeup Live", "Lab Batik Canting", "19 Provinsi", "100% Ramah Anak" })
            chips.Children.Add(MakeMarketingChip(c));
        bottomStack.Children.Add(chips);

        bottomStack.Children.Add(MakeAttributionFooter("SLIDE 01 / 06  ·  SWIPE TO SEE IN-GAME SCREENSHOTS"));
        grid.Children.Add(bottomStack);
        return grid;
    }

    // ------------------------------------------------------------------ Slide 2: Single Big In-Game Home Showcase (1080x1350)

    private static Control BuildSlide2InGameHome(Bitmap? backdrop, Bitmap? shotHome, Bitmap? emblem)
    {
        var grid = BuildSoftBackdropBase(backdrop, 212);
        var dock = new DockPanel { Margin = new Thickness(48, 42, 48, 42) };

        var header = MakeSlideHeader("IN-GAME SHOWCASE  ·  ATELIER NUSANTARA", "Tampilan Nyata dalam Game — Hidup, Lucu & Penuh Warna", emblem);
        DockPanel.SetDock(header, Dock.Top);
        dock.Children.Add(header);

        var footer = MakeAttributionFooter("SLIDE 02 / 06  ·  LIVE IN-GAME CAPTURE");
        footer.Margin = new Thickness(0, 18, 0, 0);
        DockPanel.SetDock(footer, Dock.Bottom);
        dock.Children.Add(footer);

        var centerStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 24, Margin = new Thickness(0, 18, 0, 0) };

        // Exact 1440:880 ratio frame (974 x 595) -> zero side margins, zero cropping!
        centerStack.Children.Add(MakeSnugScreenshotFrame(shotHome, "LIVE IN-GAME CAPTURE  ·  BERANDA & ANIMASI SPRITE-GEN", width: 974, height: 595));

        // 3 Crisp Numbered Feature Callout Cards
        var callouts = new Grid { ColumnDefinitions = new ColumnDefinitions("*,16,*,16,*") };
        AddCalloutCard(callouts, 0, "01", "Animasi Bernapas Halus", "Ayu, Kirana & Zahra bergerak hidup dengan sprite-gen & partikel melati 60 FPS.");
        AddCalloutCard(callouts, 2, "02", "12 Model & 8 Warna Kulit", "Merayakan keberagaman karakter Nusantara dari Aceh hingga Papua.");
        AddCalloutCard(callouts, 4, "03", "Dwi-Bahasa ID / EN", "Ganti Bahasa Indonesia & Inggris kapan saja, lengkap audio gamelan Pelog.");
        centerStack.Children.Add(callouts);

        dock.Children.Add(centerStack);
        grid.Children.Add(dock);
        return grid;
    }

    // ------------------------------------------------------------------ Slide 3: Makeup + Dress-Up Dual In-Game (1080x1350)

    private static Control BuildSlide3MakeupDressUp(Bitmap? art, Bitmap? shotMakeup, Bitmap? shotDressUp, Bitmap? emblem)
    {
        return BuildDualScreenshotSlide(
            art, emblem,
            eyebrow: "IN-GAME FEATURES  ·  MAKEUP & DRESS-UP",
            headline: "Lukis Makeup Sendiri & Padu Padan AI Stylist",
            topBadge: "IN-GAME  ·  MAKEUP MIRROR",
            topShot: shotMakeup,
            topTitle: "Cermin Makeup Kuas Langsung + Simetri Cermin",
            topDesc: "Geser kuas pada wajah model untuk eyeshadow emas, blush pastel, lipstik glossy, glitter, hingga tempel permata wajah dengan fitur Undo!",
            botBadge: "IN-GAME  ·  BUSANA & AI STYLIST",
            botShot: shotDressUp,
            botTitle: "60+ Busana Berlapis & Analisis Harmoni Warna Real-Time",
            botDesc: "Kombinasikan Kebaya, Songket, Hijab Pastel, Mahkota Suntiang, dan Aura VFX. Butuh ide? Klik 1 tombol 'Inspire Me' bersama Kak Kirana!",
            footer: "SLIDE 03 / 06  ·  ACTUAL IN-GAME SCREENSHOTS");
    }

    // ------------------------------------------------------------------ Slide 4: Batik Lab + 19 Regions Nusantara (1080x1350)

    private static Control BuildSlide4BatikNusantara(Bitmap? art, Bitmap? shotBatik, Bitmap? shotNusantara, Bitmap? emblem)
    {
        return BuildDualScreenshotSlide(
            art, emblem,
            eyebrow: "IN-GAME FEATURES  ·  WARISAN BUDAYA INDONESIA",
            headline: "Desain Kain Batik Hidup & Jelajah 19 Wilayah",
            topBadge: "IN-GAME  ·  LAB BATIK CANTING",
            topShot: shotBatik,
            topTitle: "Lukis Motif Batik & Langsung Kenakan di Busana Model!",
            topDesc: "Gunakan simetri Kawung 4-Arah, Parang Diagonal, atau Songket dengan pewarna alami Indonesia—hasil lukisanmu langsung tampil real-time di model!",
            botBadge: "IN-GAME  ·  19 WILAYAH NUSANTARA",
            botShot: shotNusantara,
            botTitle: "Belajar Budaya Aceh hingga Papua Lewat Kuis Seru",
            botDesc: "Klik pin kepulauan untuk membaca kisah wastra daerah (Ulos, Songket, Mega Mendung, Tenun Ikat, Baju Bodo, Cenderawasih) & buka koleksi eksklusif!",
            footer: "SLIDE 04 / 06  ·  ACTUAL IN-GAME SCREENSHOTS");
    }

    // ------------------------------------------------------------------ Slide 5: Runway Contest + Photo Magazine (1080x1350)

    private static Control BuildSlide5RunwayMagazine(Bitmap? art, Bitmap? shotRunway, Bitmap? shotMagazine, Bitmap? emblem)
    {
        return BuildDualScreenshotSlide(
            art, emblem,
            eyebrow: "IN-GAME FEATURES  ·  RUNWAY & MAJALAH FOTO",
            headline: "Kontes Runway Adil & Cover Majalah Nusantara",
            topBadge: "IN-GAME  ·  RUNWAY & JURI 6 KRITERIA",
            topShot: shotRunway,
            topTitle: "Penilaian Kreativitas 100% Ramah Anak — Tanpa Body Shaming",
            topDesc: "Dewan juri menilai Tema (30%), Harmoni Warna (20%), Kreativitas (20%), Makeup & Rambut (15%), Aksesori (10%), dan Bonus Budaya (5%)!",
            botBadge: "IN-GAME  ·  MAJALAH NUSANTARA",
            botShot: shotMagazine,
            botTitle: "6 Latar Ikonik Indonesia & Ekspor PNG Ber-Gerbang Orang Tua",
            botDesc: "Berpose di Borobudur, Ubud, Monas, Raja Ampat, hingga Istana Runway—lalu cetak cover majalah PNG asli dengan verifikasi aman untuk orang tua.",
            footer: "SLIDE 05 / 06  ·  ACTUAL IN-GAME SCREENSHOTS");
    }

    // ------------------------------------------------------------------ Slide 6: Boutique + Nail Art Mini-Games (1080x1350)

    private static Control BuildSlide6BoutiqueMiniGames(Bitmap? art, Bitmap? shotBoutique, Bitmap? shotNail, Bitmap? emblem)
    {
        return BuildDualScreenshotSlide(
            art, emblem,
            eyebrow: "IN-GAME FEATURES  ·  BUTIK & MINI-GAME SERU",
            headline: "Bangun Butik Impian & Main Mini-Game Kreatif",
            topBadge: "IN-GAME  ·  BUTIK & 9 SALON",
            topShot: shotBoutique,
            topTitle: "Layani Permintaan Pelanggan & Upgrade 9 Sayap Butik",
            topDesc: "Penuhi brief styling unik dari seluruh Indonesia, raih Koin Cantik & Permata Fashion, dan naik gelar dari Level 1 hingga Level 100!",
            botBadge: "IN-GAME  ·  MINI-GAME NAIL ART",
            botShot: shotNail,
            botTitle: "Hias 5 Kuku Pastel dengan Bunga Melati, Titik Batik & Kristal",
            botDesc: "Tiga mini-game kreatif siap dimainkan kapan saja untuk bonus koin, dilengkapi kredit berjalan khusus karya Ariana Mischa Fadhila!",
            footer: "SLIDE 06 / 06  ·  DOWNLOAD & PLAY ON WINDOWS / .NET 10");
    }

    // ------------------------------------------------------------------ 7. Vertical Story / Reels / TikTok Poster (1080x1920)

    private static Control BuildStoryVerticalPromo(Bitmap? verticalArt, Bitmap? shotMagazine, Bitmap? emblem)
    {
        var grid = new Grid { Background = CoutureTheme.B(CoutureTheme.CanvasBg) };

        if (verticalArt is not null)
        {
            grid.Children.Add(new Image
            {
                Source = verticalArt,
                Stretch = Stretch.UniformToFill
            });
        }

        // Top & bottom luminous readability veils
        grid.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(228, 255, 248, 244), 0.0),
                    new GradientStop(Color.FromArgb(145, 255, 248, 244), 0.21),
                    new GradientStop(Color.FromArgb(0, 255, 248, 244), 0.36),
                    new GradientStop(Color.FromArgb(0, 43, 26, 46), 0.62),
                    new GradientStop(Color.FromArgb(238, 43, 26, 46), 0.84),
                    new GradientStop(Color.Parse("#2B1A2E"), 1.0)
                }
            }
        });

        // Top Brand Masthead
        var topBox = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(56, 74, 56, 0),
            Spacing = 14
        };
        if (emblem is not null)
            topBox.Children.Add(new Image { Source = emblem, Width = 92, Height = 92, HorizontalAlignment = HorizontalAlignment.Center });

        topBox.Children.Add(new TextBlock
        {
            Text = "Indonesian Beauty",
            FontFamily = CoutureTheme.DisplayFont,
            FontSize = 86,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
            HorizontalAlignment = HorizontalAlignment.Center
        });
        topBox.Children.Add(new TextBlock
        {
            Text = "DRESS YOUR DREAMS, SHINE YOUR STYLE!",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 18,
            FontWeight = FontWeight.Bold,
            LetterSpacing = 2.6,
            Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark),
            HorizontalAlignment = HorizontalAlignment.Center
        });
        grid.Children.Add(topBox);

        // Bottom Floating In-Game Preview Card + CTA
        var botBox = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(56, 0, 56, 76),
            Spacing = 22
        };

        // Floating In-Game Magazine Screenshot Card
        if (shotMagazine is not null)
        {
            var previewGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("1.25*,20,1*") };
            var imgBorder = new Border
            {
                CornerRadius = new CornerRadius(18),
                ClipToBounds = true,
                BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
                BorderThickness = new Thickness(2),
                Child = new Image { Source = shotMagazine, Stretch = Stretch.UniformToFill, Height = 260 }
            };
            Grid.SetColumn(imgBorder, 0);

            var descStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 10 };
            descStack.Children.Add(CoutureTheme.EyebrowBadge("IN-GAME PREVIEW", Color.Parse("#6E4810"), Color.Parse("#FAECC8")));
            descStack.Children.Add(new TextBlock
            {
                Text = "Rias, Desain Batik & Tampil di Runway!",
                FontFamily = CoutureTheme.DisplayFont,
                FontSize = 30,
                FontWeight = FontWeight.SemiBold,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap
            });
            descStack.Children.Add(new TextBlock
            {
                Text = "12 Model Nusantara · 19 Provinsi · Kuas Makeup Live · AI Stylist · Ekspor Majalah PNG",
                FontFamily = CoutureTheme.SansFont,
                FontSize = 16,
                Foreground = CoutureTheme.B(Color.Parse("#FBE6EE")),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 24
            });
            Grid.SetColumn(descStack, 2);

            previewGrid.Children.Add(imgBorder);
            previewGrid.Children.Add(descStack);

            botBox.Children.Add(new Border
            {
                Background = CoutureTheme.B(Color.FromArgb(205, 58, 34, 62)),
                BorderBrush = CoutureTheme.B(Color.FromArgb(145, 230, 185, 92)),
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(26),
                Padding = new Thickness(20),
                Child = previewGrid
            });
        }

        // Glowing Pill CTA
        botBox.Children.Add(new Border
        {
            HorizontalAlignment = HorizontalAlignment.Center,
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
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(2),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(38, 16),
            Child = new TextBlock
            {
                Text = "CANTIK DENGAN GAYAMU  ✦  MAIN SEKARANG",
                FontFamily = CoutureTheme.SansFont,
                FontSize = 22,
                FontWeight = FontWeight.Bold,
                LetterSpacing = 1.6,
                Foreground = Brushes.White
            }
        });

        botBox.Children.Add(new TextBlock
        {
            Text = "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios  ·  .NET 10 + Avalonia UI + Blitz.Net",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 16,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(Color.Parse("#FCE9B8")),
            HorizontalAlignment = HorizontalAlignment.Center
        });

        grid.Children.Add(botBox);
        return grid;
    }

    // ------------------------------------------------------------------ 8. Wide 16:9 YouTube / X / LinkedIn Press Banner (1920x1080)

    private static Control BuildWideBannerPressSheet(
        Bitmap? wideArt, Bitmap? shotMakeup, Bitmap? shotBatik, Bitmap? shotRunway, Bitmap? shotMagazine, Bitmap? emblem)
    {
        var grid = new Grid { Background = CoutureTheme.B(CoutureTheme.CanvasBg) };

        if (wideArt is not null)
        {
            grid.Children.Add(new Image
            {
                Source = wideArt,
                Stretch = Stretch.UniformToFill
            });
        }

        // Right-half soft silk readability gradient preserving the princess + Borobudur on the left!
        grid.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.36, 0.5, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.62, 0.5, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(0, 255, 248, 244), 0),
                    new GradientStop(Color.FromArgb(228, 255, 248, 244), 0.72),
                    new GradientStop(Color.FromArgb(245, 255, 248, 244), 1)
                }
            }
        });

        // Right-half Editorial Layout + 2x2 In-Game Bento Gallery
        var rightCol = new StackPanel
        {
            Width = 1040,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 36, 56, 56),
            Spacing = 18
        };

        var brandRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14, VerticalAlignment = VerticalAlignment.Center };
        if (emblem is not null)
            brandRow.Children.Add(new Image { Source = emblem, Width = 54, Height = 54 });
        brandRow.Children.Add(new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Children =
            {
                new TextBlock
                {
                    Text = "SYUBADUBIN STUDIOS  ·  ARIANA MISCHA FADHILA",
                    FontFamily = CoutureTheme.SansFont,
                    FontSize = 14,
                    FontWeight = FontWeight.Bold,
                    LetterSpacing = 2.0,
                    Foreground = CoutureTheme.B(CoutureTheme.AccentGold)
                },
                new TextBlock
                {
                    Text = "Indonesian Beauty",
                    FontFamily = CoutureTheme.DisplayFont,
                    FontSize = 64,
                    FontWeight = FontWeight.SemiBold,
                    Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
                }
            }
        });
        rightCol.Children.Add(brandRow);

        rightCol.Children.Add(new TextBlock
        {
            Text = "Dress Your Dreams, Shine Your Style!  —  Game Fashion, Makeup, Batik Canting & Butik 2D Nusantara ramah anak.",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 20,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark),
            TextWrapping = TextWrapping.Wrap
        });

        // 2x2 Real In-Game Annotated Bento Showcase!
        var bento = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,18,*"),
            RowDefinitions = new RowDefinitions("Auto,18,Auto")
        };
        AddMiniShotCard(bento, 0, 0, shotMakeup, "01 · Makeup Mirror Live", "Kuas lembut + Simetri Cermin + Permata");
        AddMiniShotCard(bento, 2, 0, shotBatik, "02 · Lab Batik Canting", "Lukis Batik & langsung pakai di model!");
        AddMiniShotCard(bento, 0, 2, shotRunway, "03 · Kontes Runway Adil", "6 kriteria kreatif · Bebas body shaming");
        AddMiniShotCard(bento, 2, 2, shotMagazine, "04 · Majalah Nusantara", "6 latar Indonesia + Ekspor PNG aman");
        rightCol.Children.Add(bento);

        var pillsRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        foreach (string p in new[] { ".NET 10 + Avalonia UI + Blitz.Net", "12 Model Nusantara", "19 Provinsi", "Audio Gamelan Pelog", "ID / EN" })
            pillsRow.Children.Add(MakeMarketingChip(p));
        rightCol.Children.Add(pillsRow);

        grid.Children.Add(rightCol);

        // Bottom Signature Golden Ribbon
        grid.Children.Add(new Border
        {
            VerticalAlignment = VerticalAlignment.Bottom,
            Height = 46,
            Background = CoutureTheme.B(Color.Parse("#2B1A2E")),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(0, 2, 0, 0),
            Child = new TextBlock
            {
                Text = "✦   DIBUAT OLEH ARIANA MISCHA FADHILA DARI SYUBADUBIN STUDIOS   ✦   CANTIK DENGAN GAYAMU, BERSINAR DENGAN KREATIVITASMU!   ✦",
                FontFamily = CoutureTheme.SansFont,
                FontSize = 15,
                FontWeight = FontWeight.Bold,
                LetterSpacing = 1.6,
                Foreground = CoutureTheme.B(Color.Parse("#FCE9B8")),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        });

        return grid;
    }

    // ------------------------------------------------------------------ Shared Editorial Builders

    private static Control BuildDualScreenshotSlide(
        Bitmap? backdrop, Bitmap? emblem,
        string eyebrow, string headline,
        string topBadge, Bitmap? topShot, string topTitle, string topDesc,
        string botBadge, Bitmap? botShot, string botTitle, string botDesc,
        string footer)
    {
        var grid = BuildSoftBackdropBase(backdrop, 224);
        var dock = new DockPanel { Margin = new Thickness(46, 38, 46, 38) };

        var header = MakeSlideHeader(eyebrow, headline, emblem);
        DockPanel.SetDock(header, Dock.Top);
        dock.Children.Add(header);

        var foot = MakeAttributionFooter(footer);
        foot.Margin = new Thickness(0, 18, 0, 0);
        DockPanel.SetDock(foot, Dock.Bottom);
        dock.Children.Add(foot);

        var center = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 22, Margin = new Thickness(0, 18, 0, 0) };
        center.Children.Add(MakeEditorialZigZagShotRow(topBadge, topShot, topTitle, topDesc, imageOnLeft: true));
        center.Children.Add(MakeEditorialZigZagShotRow(botBadge, botShot, botTitle, botDesc, imageOnLeft: false));
        dock.Children.Add(center);

        grid.Children.Add(dock);
        return grid;
    }

    private static Control BuildSquareArtSpotlight(Bitmap? art, Bitmap? emblem)
    {
        var grid = new Grid { Background = CoutureTheme.B(CoutureTheme.CanvasBg) };
        if (art is not null)
            grid.Children.Add(new Image { Source = art, Stretch = Stretch.UniformToFill });

        grid.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.52, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1.0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(0, 43, 26, 46), 0),
                    new GradientStop(Color.FromArgb(215, 43, 26, 46), 0.72),
                    new GradientStop(Color.FromArgb(245, 43, 26, 46), 1)
                }
            }
        });

        var topBadge = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(38),
            Background = CoutureTheme.B(Color.FromArgb(236, 255, 253, 251)),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1.5),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(16, 8),
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Children =
                {
                    emblem is not null ? new Image { Source = emblem, Width = 30, Height = 30 } : new Border(),
                    new TextBlock
                    {
                        Text = "INDONESIAN BEAUTY  ·  FEATURE SPOTLIGHT",
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 13.5,
                        FontWeight = FontWeight.Bold,
                        LetterSpacing = 1.6,
                        Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
                        VerticalAlignment = VerticalAlignment.Center
                    }
                }
            }
        };
        grid.Children.Add(topBadge);

        var bottom = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(46, 0, 46, 42),
            Spacing = 10
        };
        bottom.Children.Add(CoutureTheme.EyebrowBadge("MAKEUP MIRROR + LIVING BATIK CANTING", Color.Parse("#6E4810"), Color.Parse("#FAECC8")));
        bottom.Children.Add(new TextBlock
        {
            Text = "Rias Cantik & Lukis Batik Sendiri!",
            FontFamily = CoutureTheme.DisplayFont,
            FontSize = 54,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.White
        });
        bottom.Children.Add(new TextBlock
        {
            Text = "Kreasikan motif Batik Kawung & Parang dengan canting digital, padukan eyeshadow emas, lalu pakai langsung di panggung runway Nusantara!",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 18.5,
            Foreground = CoutureTheme.B(Color.Parse("#FBE6EE")),
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 27
        });
        bottom.Children.Add(new TextBlock
        {
            Text = "✦  Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios  ·  .NET 10 + Avalonia UI + Blitz.Net",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 14.5,
            FontWeight = FontWeight.Bold,
            Foreground = CoutureTheme.B(Color.Parse("#FCE9B8")),
            Margin = new Thickness(0, 6, 0, 0)
        });

        grid.Children.Add(bottom);
        return grid;
    }

    private static Control MakeSnugScreenshotFrame(Bitmap? shot, string badge, double width, double height)
    {
        var overlay = new Grid { Width = width, Height = height };
        if (shot is not null)
        {
            overlay.Children.Add(new Border
            {
                CornerRadius = new CornerRadius(18),
                ClipToBounds = true,
                Child = new Image { Source = shot, Stretch = Stretch.UniformToFill }
            });
        }

        overlay.Children.Add(new Border
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(14),
            Background = CoutureTheme.B(Color.FromArgb(228, 43, 26, 46)),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1.5),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(14, 5),
            Child = new TextBlock
            {
                Text = badge,
                FontFamily = CoutureTheme.SansFont,
                FontSize = 11.5,
                FontWeight = FontWeight.Bold,
                LetterSpacing = 1.1,
                Foreground = CoutureTheme.B(Color.Parse("#FCE9B8"))
            }
        });

        return CoutureTheme.DoubleBezel(overlay, new Thickness(0), 24, Color.Parse("#FFF8F4"));
    }

    private static Control MakeEditorialZigZagShotRow(string badge, Bitmap? shot, string title, string desc, bool imageOnLeft)
    {
        // Exact 1440:880 ratio (592 x 362) — full sharp screenshot with ZERO white margins and ZERO overlap!
        var shotBox = new Border
        {
            Width = 592,
            Height = 362,
            CornerRadius = new CornerRadius(16),
            ClipToBounds = true,
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1.5),
            BoxShadow = CoutureTheme.AmbientCardShadow,
            Child = shot is not null ? new Image { Source = shot, Stretch = Stretch.UniformToFill } : new Border()
        };

        var captionBox = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 12
        };
        captionBox.Children.Add(CoutureTheme.EyebrowBadge(badge, Color.Parse("#6E4810"), Color.Parse("#FAECC8")));
        captionBox.Children.Add(new TextBlock
        {
            Text = title,
            FontFamily = CoutureTheme.DisplayFont,
            FontSize = 27,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 33
        });
        captionBox.Children.Add(new TextBlock
        {
            Text = desc,
            FontFamily = CoutureTheme.SansFont,
            FontSize = 15.5,
            Foreground = CoutureTheme.B(CoutureTheme.InkSecondary),
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 23.5
        });

        var row = new Grid
        {
            ColumnDefinitions = imageOnLeft
                ? new ColumnDefinitions("Auto,22,*")
                : new ColumnDefinitions("*,22,Auto")
        };

        Grid.SetColumn(shotBox, imageOnLeft ? 0 : 2);
        Grid.SetColumn(captionBox, imageOnLeft ? 2 : 0);
        row.Children.Add(shotBox);
        row.Children.Add(captionBox);

        return CoutureTheme.DoubleBezel(row, new Thickness(16, 16), 24);
    }

    private static Grid BuildSoftBackdropBase(Bitmap? bg, byte veilAlpha)
    {
        var grid = new Grid { Background = CoutureTheme.B(CoutureTheme.CanvasBg) };
        if (bg is not null)
        {
            grid.Children.Add(new Image { Source = bg, Stretch = Stretch.UniformToFill });
            grid.Children.Add(new Border { Background = CoutureTheme.B(Color.FromArgb(veilAlpha, 255, 248, 244)) });
        }
        return grid;
    }

    private static Control MakeSlideHeader(string eyebrow, string headline, Bitmap? emblem)
    {
        var row = new DockPanel();
        if (emblem is not null)
        {
            var img = new Image { Source = emblem, Width = 62, Height = 62, Margin = new Thickness(0, 0, 16, 0) };
            DockPanel.SetDock(img, Dock.Left);
            row.Children.Add(img);
        }

        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 4 };
        text.Children.Add(CoutureTheme.EyebrowBadge(eyebrow));
        text.Children.Add(new TextBlock
        {
            Text = headline,
            FontFamily = CoutureTheme.DisplayFont,
            FontSize = 36,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
            TextWrapping = TextWrapping.Wrap
        });
        row.Children.Add(text);
        return row;
    }

    private static Control MakeScreenshotFrame(Bitmap? shot, string badge, double height)
    {
        var overlay = new Grid();
        if (shot is not null)
        {
            overlay.Children.Add(new Border
            {
                CornerRadius = new CornerRadius(18),
                ClipToBounds = true,
                Child = new Image { Source = shot, Stretch = Stretch.Uniform, Height = height }
            });
        }

        overlay.Children.Add(new Border
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(16),
            Background = CoutureTheme.B(Color.FromArgb(232, 43, 26, 46)),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1.5),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(16, 6),
            Child = new TextBlock
            {
                Text = badge,
                FontFamily = CoutureTheme.SansFont,
                FontSize = 12.5,
                FontWeight = FontWeight.Bold,
                LetterSpacing = 1.2,
                Foreground = CoutureTheme.B(Color.Parse("#FCE9B8"))
            }
        });

        return CoutureTheme.DoubleBezel(overlay, new Thickness(0), 24, Color.Parse("#FFF8F4"));
    }

    private static Control MakeAnnotatedShotRow(string badge, Bitmap? shot, string title, string desc)
    {
        var stack = new StackPanel { Spacing = 10 };
        stack.Children.Add(MakeScreenshotFrame(shot, badge, height: 375));
        stack.Children.Add(new StackPanel
        {
            Spacing = 3,
            Margin = new Thickness(6, 2, 6, 0),
            Children =
            {
                new TextBlock
                {
                    Text = title,
                    FontFamily = CoutureTheme.SansFont,
                    FontSize = 20,
                    FontWeight = FontWeight.Bold,
                    Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
                },
                new TextBlock
                {
                    Text = desc,
                    FontFamily = CoutureTheme.SansFont,
                    FontSize = 15,
                    Foreground = CoutureTheme.B(CoutureTheme.InkSecondary),
                    TextWrapping = TextWrapping.Wrap,
                    LineHeight = 22
                }
            }
        });

        return CoutureTheme.DoubleBezel(stack, new Thickness(14, 12), 24);
    }

    private static void AddCalloutCard(Grid grid, int col, string number, string title, string desc)
    {
        var card = new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceCard),
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1.5),
            CornerRadius = new CornerRadius(20),
            Padding = new Thickness(18, 16),
            BoxShadow = CoutureTheme.AmbientCardShadow,
            Child = new StackPanel
            {
                Spacing = 6,
                Children =
                {
                    new TextBlock
                    {
                        Text = number,
                        FontFamily = CoutureTheme.DisplayFont,
                        FontSize = 26,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.AccentRose)
                    },
                    new TextBlock
                    {
                        Text = title,
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 16.5,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
                        TextWrapping = TextWrapping.Wrap
                    },
                    new TextBlock
                    {
                        Text = desc,
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 13.5,
                        Foreground = CoutureTheme.B(CoutureTheme.InkSecondary),
                        TextWrapping = TextWrapping.Wrap,
                        LineHeight = 20
                    }
                }
            }
        };
        Grid.SetColumn(card, col);
        grid.Children.Add(card);
    }

    private static void AddMiniShotCard(Grid bento, int col, int row, Bitmap? shot, string title, string subtitle)
    {
        var stack = new StackPanel { Spacing = 8 };
        if (shot is not null)
        {
            stack.Children.Add(new Border
            {
                CornerRadius = new CornerRadius(14),
                ClipToBounds = true,
                BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
                BorderThickness = new Thickness(1),
                Child = new Image { Source = shot, Stretch = Stretch.UniformToFill, Height = 235 }
            });
        }
        stack.Children.Add(new TextBlock
        {
            Text = title,
            FontFamily = CoutureTheme.SansFont,
            FontSize = 16.5,
            FontWeight = FontWeight.Bold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
        });
        stack.Children.Add(new TextBlock
        {
            Text = subtitle,
            FontFamily = CoutureTheme.SansFont,
            FontSize = 13.5,
            Foreground = CoutureTheme.B(CoutureTheme.InkSecondary)
        });

        var card = CoutureTheme.DoubleBezel(stack, new Thickness(12, 10), 20);
        Grid.SetColumn(card, col);
        Grid.SetRow(card, row);
        bento.Children.Add(card);
    }

    private static Border MakeMarketingChip(string text) => new()
    {
        Background = CoutureTheme.B(CoutureTheme.SurfaceGoldTint),
        BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
        BorderThickness = new Thickness(1.2),
        CornerRadius = new CornerRadius(999),
        Padding = new Thickness(14, 7),
        Child = new TextBlock
        {
            Text = text,
            FontFamily = CoutureTheme.SansFont,
            FontSize = 13.5,
            FontWeight = FontWeight.Bold,
            Foreground = CoutureTheme.B(Color.Parse("#54360E"))
        }
    };

    private static Border MakeAttributionFooter(string rightTag) => new()
    {
        Background = CoutureTheme.B(Color.Parse("#2B1A2E")),
        BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
        BorderThickness = new Thickness(1.5),
        CornerRadius = new CornerRadius(999),
        Padding = new Thickness(22, 11),
        Child = new DockPanel
        {
            Children =
            {
                new TextBlock
                {
                    Text = "✦  Dibuat oleh Ariana Mischa Fadhila · Syubadubin Studios",
                    FontFamily = CoutureTheme.SansFont,
                    FontSize = 13.5,
                    FontWeight = FontWeight.Bold,
                    Foreground = CoutureTheme.B(Color.Parse("#FCE9B8"))
                },
                new TextBlock
                {
                    Text = rightTag,
                    FontFamily = CoutureTheme.SansFont,
                    FontSize = 12,
                    FontWeight = FontWeight.SemiBold,
                    LetterSpacing = 1.0,
                    Foreground = CoutureTheme.B(Color.Parse("#F7B8CC")),
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Center
                }
            }
        }
    };
}
