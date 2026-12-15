using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Blitz.Net.Audio;
using Blitz.Net.Avalonia;
using IndonesianBeauty.Core.Data;
using IndonesianBeauty.Core.Models;
using IndonesianBeauty.Core.Services;
using IndonesianBeauty.Engine;
using IndonesianBeauty.UI.Theme;

namespace IndonesianBeauty.UI;

public enum StudioTab
{
    Home,
    Character,
    Makeup,
    DressUp,
    Batik,
    Nusantara,
    Contest,
    Story,
    Boutique,
    MiniGames,
    Photo,
    Credits
}

/// <summary>
/// Cross-platform root studio view shared identically across Desktop (Windows, Linux, macOS) and Android!
/// </summary>
public sealed partial class MainStudioView : UserControl, IDisposable
{
    private readonly PlayerSaveService _saveService = new();
    private readonly PlayerProfile _profile;
    private readonly LocalizationService _loc = new();
    private readonly AssetCache _assetCache;
    private readonly IndonesianBeautyGame _game;
    private readonly NusantaraAudioEngine _audio;
    private readonly Random _rng = new();

    private readonly BlitzView _blitzView;
    private readonly Border _panelHost;
    private readonly StackPanel _navBarRow;
    private readonly TextBlock _coinsText;
    private readonly TextBlock _gemsText;
    private readonly TextBlock _levelText;
    private readonly Button _langIdBtn;
    private readonly Button _langEnBtn;
    private readonly Button _audioBtn;
    private readonly SideScrollingCreditsBar _creditsRibbon;
    private readonly Border _toastBanner;
    private readonly TextBlock _toastText;
    private readonly Border _stageCaptionPill;
    private readonly TextBlock _stageCaptionText;
    private readonly Grid _rootOverlayGrid;
    private Border? _parentalModal;

    private StudioTab _activeTab = StudioTab.Home;
    private GarmentSlot _selectedWardrobeSlot = GarmentSlot.Top;
    private MakeupStep _selectedMakeupStep = MakeupStep.Eyes;
    private string _selectedRegionId = "jateng";
    private string _selectedContestId = "princess-of-java";
    private ContestScoreBreakdown? _lastContestResult;
    private int _selectedStoryChapter = 1;
    private int _activeClientIndex;
    private int _activeMiniGameIndex;

    private int _colorQuizIndex;
    private string? _colorQuizFeedback;
    private readonly List<MemoryCardState> _memoryCards = [];
    private int _memoryFirstPick = -1;
    private int _memoryMoves;
    private int _memoryMatches;
    private bool _memoryLocked;
    private string? _triviaFeedback;
    private string? _boutiqueFeedback;
    private string? _storyFeedback;

    public MainStudioView(Func<AudioMixer, IAudioOutput?>? audioOutputFactory = null, bool silentAudio = false)
    {
        _profile = _saveService.LoadOrCreateDefault();
        _loc.Language = string.Equals(_profile.PreferredLanguage, "en", StringComparison.OrdinalIgnoreCase)
            ? AppLanguage.English
            : AppLanguage.Indonesian;

        // Cross-platform embedded avares:// stream loader (works identically on Desktop single-file & Android APK!)
        _assetCache = new AssetCache(streamResolver: relPath =>
        {
            try
            {
                var uri = new Uri($"avares://IndonesianBeauty.UI/Assets/{relPath}");
                return AssetLoader.Exists(uri) ? AssetLoader.Open(uri) : null;
            }
            catch
            {
                return null;
            }
        });

        _game = new IndonesianBeautyGame(_profile, _assetCache) { IsIndonesian = _loc.IsIndonesian };
        _audio = new NusantaraAudioEngine(audioOutputFactory, silent: silentAudio)
        {
            MusicEnabled = _profile.MusicEnabled,
            SfxEnabled = _profile.SfxEnabled
        };

        _game.PaintStrokeCompleted += () => Dispatcher.UIThread.Post(() =>
        {
            _audio.PlayBrush();
            if (_activeTab == StudioTab.Batik)
            {
                _profile.BatikDesignsCreated++;
                _profile.ActiveLook.UseCustomBatikOnGarment = true;
            }
        });
        _game.NailSelected += _ => Dispatcher.UIThread.Post(() =>
        {
            _audio.PlaySparkle();
            if (_activeTab == StudioTab.MiniGames && _activeMiniGameIndex == 0)
                RenderActivePanel();
        });

        Background = CoutureTheme.B(CoutureTheme.CanvasBg);
        var emblemBmp = CoutureTheme.LoadResourceBitmap("Art/app-emblem.png");

        _coinsText = new TextBlock { FontFamily = CoutureTheme.SansFont, FontSize = 12.5, FontWeight = FontWeight.Bold, Foreground = CoutureTheme.B(CoutureTheme.InkPrimary) };
        _gemsText = new TextBlock { FontFamily = CoutureTheme.SansFont, FontSize = 12.5, FontWeight = FontWeight.Bold, Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark) };
        _levelText = new TextBlock { FontFamily = CoutureTheme.SansFont, FontSize = 11.5, FontWeight = FontWeight.SemiBold, Foreground = CoutureTheme.B(CoutureTheme.InkSecondary) };

        _langIdBtn = MakeCompactLangButton("ID", () => SetLanguage(AppLanguage.Indonesian));
        _langEnBtn = MakeCompactLangButton("EN", () => SetLanguage(AppLanguage.English));
        _audioBtn = new Button
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceSoft),
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(10, 5),
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand),
            Content = CoutureTheme.MakeIcon(CoutureTheme.IconSound, CoutureTheme.AccentRoseDark, 14)
        };
        _audioBtn.Click += (_, _) => ToggleAudio();

        _navBarRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 4,
            VerticalAlignment = VerticalAlignment.Center
        };

        var headerIsland = BuildHeaderIsland(emblemBmp);

        _blitzView = new BlitzView
        {
            Game = _game,
            ScaleMode = ScaleMode.Stretch,
            IsRunning = true
        };
        RenderOptions.SetBitmapInterpolationMode(_blitzView, BitmapInterpolationMode.HighQuality);

        _stageCaptionText = new TextBlock
        {
            FontFamily = CoutureTheme.SansFont,
            FontSize = 11,
            FontWeight = FontWeight.SemiBold,
            LetterSpacing = 1.1,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
        };
        _stageCaptionPill = new Border
        {
            Background = CoutureTheme.B(Color.FromArgb(228, 255, 253, 251)),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(14, 5),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(14),
            Child = _stageCaptionText
        };

        var stageOverlay = new Grid
        {
            Children =
            {
                new Border
                {
                    CornerRadius = new CornerRadius(19),
                    ClipToBounds = true,
                    Child = _blitzView
                },
                _stageCaptionPill
            }
        };

        var stageFrame = CoutureTheme.DoubleBezel(stageOverlay, innerPadding: new Thickness(0), outerRadius: 26, innerBg: Color.Parse("#FFF6F2"));

        _panelHost = new Border
        {
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var mainGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("1.32*,14,1.0*"),
            Margin = new Thickness(14, 6, 14, 10)
        };
        Grid.SetColumn(stageFrame, 0);
        Grid.SetColumn(_panelHost, 2);
        mainGrid.Children.Add(stageFrame);
        mainGrid.Children.Add(_panelHost);

        _creditsRibbon = new SideScrollingCreditsBar { ZIndex = 10 };
        _creditsRibbon.Clicked += () => SwitchTab(StudioTab.Credits);

        _toastText = new TextBlock
        {
            FontFamily = CoutureTheme.SansFont,
            FontSize = 12.5,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.White
        };
        _toastBanner = new Border
        {
            Background = CoutureTheme.B(Color.Parse("#2B1A2E")),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1.5),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(18, 8),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, 48),
            IsVisible = false,
            BoxShadow = CoutureTheme.FloatingIslandShadow,
            Child = _toastText
        };

        var pageLayout = new DockPanel();
        DockPanel.SetDock(headerIsland, Dock.Top);
        DockPanel.SetDock(_creditsRibbon, Dock.Bottom);
        pageLayout.Children.Add(headerIsland);
        pageLayout.Children.Add(_creditsRibbon);
        pageLayout.Children.Add(mainGrid);

        _rootOverlayGrid = new Grid
        {
            Children = { pageLayout, _toastBanner }
        };
        Content = _rootOverlayGrid;

        InitMemoryGame();
        RebuildNavTabs();
        RefreshHud();
        SwitchTab(StudioTab.Home);
    }

    private Border BuildHeaderIsland(Bitmap? emblemBmp)
    {
        var brandStack = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10,
            VerticalAlignment = VerticalAlignment.Center
        };
        if (emblemBmp is not null)
        {
            brandStack.Children.Add(new Image
            {
                Source = emblemBmp,
                Width = 34,
                Height = 34,
                VerticalAlignment = VerticalAlignment.Center
            });
        }
        var titleBlock = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        titleBlock.Children.Add(new TextBlock
        {
            Text = "Indonesian Beauty",
            FontFamily = CoutureTheme.DisplayFont,
            FontSize = 18,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
        });
        titleBlock.Children.Add(new TextBlock
        {
            Text = "SYUBADUBIN STUDIOS",
            FontFamily = CoutureTheme.SansFont,
            FontSize = 9.5,
            FontWeight = FontWeight.Bold,
            LetterSpacing = 1.6,
            Foreground = CoutureTheme.B(CoutureTheme.AccentGold)
        });
        brandStack.Children.Add(titleBlock);

        var statsStack = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 7,
            VerticalAlignment = VerticalAlignment.Center
        };
        statsStack.Children.Add(MakeStatPill(CoutureTheme.IconCoin, CoutureTheme.AccentGold, _coinsText, CoutureTheme.SurfaceGoldTint));
        statsStack.Children.Add(MakeStatPill(CoutureTheme.IconGem, CoutureTheme.AccentRose, _gemsText, CoutureTheme.AccentRoseSoft));
        statsStack.Children.Add(new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceSoft),
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(10, 5),
            Child = _levelText
        });
        statsStack.Children.Add(new Border
        {
            Background = CoutureTheme.B(CoutureTheme.OuterBezelBg),
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(3),
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 2,
                Children = { _langIdBtn, _langEnBtn }
            }
        });
        statsStack.Children.Add(_audioBtn);

        var topBrandRow = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        Grid.SetColumn(brandStack, 0);
        Grid.SetColumn(statsStack, 2);
        topBrandRow.Children.Add(brandStack);
        topBrandRow.Children.Add(statsStack);

        var navScroller = new ScrollViewer
        {
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Hidden,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            HorizontalAlignment = HorizontalAlignment.Center,
            Content = _navBarRow
        };

        var navRowWrap = new Border
        {
            Margin = new Thickness(0, 7, 0, 0),
            Padding = new Thickness(6, 4),
            Background = CoutureTheme.B(CoutureTheme.SurfaceSoft),
            BorderBrush = CoutureTheme.B(CoutureTheme.Hairline),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(999),
            Child = navScroller
        };

        return new Border
        {
            Margin = new Thickness(14, 8, 14, 4),
            Background = CoutureTheme.B(CoutureTheme.SurfaceCard),
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(24),
            Padding = new Thickness(14, 8),
            BoxShadow = CoutureTheme.FloatingIslandShadow,
            Child = new StackPanel
            {
                Children = { topBrandRow, navRowWrap }
            }
        };
    }

    private static Border MakeStatPill(string icon, Color iconColor, TextBlock valueText, Color bg) => new()
    {
        Background = CoutureTheme.B(bg),
        BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(999),
        Padding = new Thickness(10, 5),
        Child = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 5,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { CoutureTheme.MakeIcon(icon, iconColor, 13), valueText }
        }
    };

    private static Button MakeCompactLangButton(string label, Action onClick)
    {
        var btn = new Button
        {
            Content = new TextBlock { Text = label, FontFamily = CoutureTheme.SansFont, FontSize = 11, FontWeight = FontWeight.Bold },
            CornerRadius = new CornerRadius(999),
            Padding = new Thickness(9, 3),
            BorderThickness = new Thickness(0),
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
        };
        btn.Click += (_, _) => onClick();
        return btn;
    }

    private void RebuildNavTabs()
    {
        _navBarRow.Children.Clear();
        (StudioTab Tab, string Key)[] tabs =
        [
            (StudioTab.Home, "nav.home"),
            (StudioTab.Character, "nav.character"),
            (StudioTab.Makeup, "nav.makeup"),
            (StudioTab.DressUp, "nav.dressup"),
            (StudioTab.Batik, "nav.batik"),
            (StudioTab.Nusantara, "nav.nusantara"),
            (StudioTab.Contest, "nav.contest"),
            (StudioTab.Story, "nav.story"),
            (StudioTab.Boutique, "nav.boutique"),
            (StudioTab.MiniGames, "nav.minigames"),
            (StudioTab.Photo, "nav.photo"),
            (StudioTab.Credits, "nav.credits")
        ];

        foreach (var (tab, key) in tabs)
        {
            bool active = tab == _activeTab;
            var btn = new Button
            {
                Content = new TextBlock
                {
                    Text = _loc.T(key),
                    FontFamily = CoutureTheme.SansFont,
                    FontSize = 12,
                    FontWeight = active ? FontWeight.Bold : FontWeight.SemiBold,
                    Foreground = CoutureTheme.B(active ? Colors.White : CoutureTheme.InkSecondary)
                },
                Background = CoutureTheme.B(active ? CoutureTheme.AccentRose : Colors.Transparent),
                BorderBrush = CoutureTheme.B(active ? CoutureTheme.AccentRoseDark : Colors.Transparent),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(11, 5),
                Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
            };
            btn.Click += (_, _) => SwitchTab(tab);
            _navBarRow.Children.Add(btn);
        }
    }

    public void SwitchTab(StudioTab tab)
    {
        _activeTab = tab;
        _audio.PlayClick();

        _game.Mode = tab switch
        {
            StudioTab.Home => StageMode.HomeShowcase,
            StudioTab.Character => StageMode.CharacterStudio,
            StudioTab.Makeup => StageMode.MakeupStudio,
            StudioTab.DressUp => StageMode.DressUpStudio,
            StudioTab.Batik => StageMode.BatikStudio,
            StudioTab.Nusantara => StageMode.DressUpStudio,
            StudioTab.Contest => StageMode.RunwayShow,
            StudioTab.Story => StageMode.DressUpStudio,
            StudioTab.Boutique => StageMode.DressUpStudio,
            StudioTab.MiniGames => _activeMiniGameIndex == 0 ? StageMode.NailSalon : StageMode.DressUpStudio,
            StudioTab.Photo => StageMode.PhotoMagazine,
            StudioTab.Credits => StageMode.CreditsStage,
            _ => StageMode.HomeShowcase
        };

        if (tab == StudioTab.Contest)
            _game.TriggerRunwayEntrance();

        _stageCaptionText.Text = tab switch
        {
            StudioTab.Home => _loc.Pick("LIVE SPRITE-GEN NUSANTARA SHOWCASE", "PAMERAN ANIMASI SPRITE-GEN NUSANTARA"),
            StudioTab.Character => _loc.Pick("CHARACTER CREATOR ATELIER", "STUDIO KREATOR KARAKTER"),
            StudioTab.Makeup => _loc.Pick("INTERACTIVE MAKEUP MIRROR — PAINT WITH BRUSH", "CERMIN MAKEUP INTERAKTIF — LUKIS DENGAN KUAS"),
            StudioTab.DressUp => _loc.Pick("COUTURE DRESS-UP & HAIR SALON", "STUDIO BUSANA & SALON RAMBUT"),
            StudioTab.Batik => _loc.Pick("LIVING BATIK CANTING CANVAS", "KANVAS BATIK CANTING INTERAKTIF"),
            StudioTab.Nusantara => _loc.Pick("NUSANTARA HERITAGE JOURNEY", "JELAJAH BUDAYA NUSANTARA"),
            StudioTab.Contest => _loc.Pick("GRAND NUSANTARA RUNWAY STAGE", "PANGGUNG RUNWAY AGUNG NUSANTARA"),
            StudioTab.Story => _loc.Pick("STORY MODE · INDONESIAN FASHION STAR", "MODE CERITA · BINTANG FASHION INDONESIA"),
            StudioTab.Boutique => _loc.Pick("MY DREAM BOUTIQUE SALON", "BUTIK & SALON IMPIANKU"),
            StudioTab.MiniGames => _loc.Pick("CREATIVE FASHION MINI-GAMES", "MINI-GAME FASHION KREATIF"),
            StudioTab.Photo => _loc.Pick("INDONESIAN BEAUTY MAGAZINE STUDIO", "STUDIO FOTO MAJALAH INDONESIAN BEAUTY"),
            StudioTab.Credits => _loc.Pick("SYUBADUBIN STUDIOS · ARIANA MISCHA FADHILA", "SYUBADUBIN STUDIOS · ARIANA MISCHA FADHILA"),
            _ => "INDONESIAN BEAUTY"
        };

        RebuildNavTabs();
        RenderActivePanel();
    }

    private void RenderActivePanel()
    {
        Control body = _activeTab switch
        {
            StudioTab.Home => BuildHomePanel(),
            StudioTab.Character => BuildCharacterPanel(),
            StudioTab.Makeup => BuildMakeupPanel(),
            StudioTab.DressUp => BuildDressUpPanel(),
            StudioTab.Batik => BuildBatikPanel(),
            StudioTab.Nusantara => BuildNusantaraPanel(),
            StudioTab.Contest => BuildContestPanel(),
            StudioTab.Story => BuildStoryPanel(),
            StudioTab.Boutique => BuildBoutiquePanel(),
            StudioTab.MiniGames => BuildMiniGamesPanel(),
            StudioTab.Photo => BuildPhotoPanel(),
            StudioTab.Credits => BuildCreditsPanel(),
            _ => BuildHomePanel()
        };

        var scroller = new ScrollViewer
        {
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            Content = body
        };
        _panelHost.Child = CoutureTheme.DoubleBezel(scroller, innerPadding: new Thickness(18, 16), outerRadius: 26);
    }

    private void RefreshHud()
    {
        _coinsText.Text = _profile.BeautyCoins.ToString("N0");
        _gemsText.Text = _profile.FashionGems.ToString("N0");
        string rank = PlayerProfile.GetRankTitle(_profile.Level, _loc.IsIndonesian);
        _levelText.Text = $"Lv.{_profile.Level} · {rank}";

        bool id = _loc.IsIndonesian;
        _langIdBtn.Background = CoutureTheme.B(id ? CoutureTheme.AccentRose : Colors.Transparent);
        ((TextBlock)_langIdBtn.Content!).Foreground = CoutureTheme.B(id ? Colors.White : CoutureTheme.InkSecondary);
        _langEnBtn.Background = CoutureTheme.B(!id ? CoutureTheme.AccentRose : Colors.Transparent);
        ((TextBlock)_langEnBtn.Content!).Foreground = CoutureTheme.B(!id ? Colors.White : CoutureTheme.InkSecondary);

        bool audioOn = _audio.MusicEnabled || _audio.SfxEnabled;
        _audioBtn.Background = CoutureTheme.B(audioOn ? CoutureTheme.SurfaceSoft : CoutureTheme.OuterBezelBg);
        _creditsRibbon.SetText(id);
    }

    private void SetLanguage(AppLanguage lang)
    {
        _loc.Language = lang;
        _profile.PreferredLanguage = lang == AppLanguage.Indonesian ? "id" : "en";
        _game.IsIndonesian = _loc.IsIndonesian;
        _audio.PlayClick();
        RebuildNavTabs();
        RefreshHud();
        SwitchTab(_activeTab);
        SaveProgressQuietly();
    }

    private void ToggleAudio()
    {
        bool next = !(_audio.MusicEnabled || _audio.SfxEnabled);
        _audio.MusicEnabled = next;
        _audio.SfxEnabled = next;
        _profile.MusicEnabled = next;
        _profile.SfxEnabled = next;
        RefreshHud();
        ShowToast(next ? _loc.T("common.sound.on") : _loc.T("common.sound.off"));
        SaveProgressQuietly();
    }

    public void SaveProgressQuietly()
    {
        try { _saveService.Save(_profile); }
        catch { /* non-fatal */ }
    }

    private void ShowToast(string message)
    {
        _toastText.Text = message;
        _toastBanner.IsVisible = true;
        var current = message;
        DispatcherTimer.RunOnce(() =>
        {
            if (_toastText.Text == current)
                _toastBanner.IsVisible = false;
        }, TimeSpan.FromSeconds(2.4));
    }

    public async Task CaptureScreenshotsAsync(string outDir, Control rootToRender)
    {
        Directory.CreateDirectory(outDir);
        (StudioTab Tab, string FileName, AppLanguage Lang, Action? Prep)[] shots =
        [
            (StudioTab.Home, "01-home-hub-id.png", AppLanguage.Indonesian, null),
            (StudioTab.Home, "01-home-hub-en.png", AppLanguage.English, null),
            (StudioTab.Character, "02-character-creator.png", AppLanguage.English, null),
            (StudioTab.Makeup, "03-makeup-studio.png", AppLanguage.English, () =>
            {
                _game.MakeupBuffer.PaintSegment(82, 108, 102, 106, MakeupToolType.EyeshadowBrush, 0xE6B96Bu, 14, 0.7f, true);
                _game.MakeupBuffer.PaintSegment(76, 152, 86, 156, MakeupToolType.BlushPuff, 0xF38BA8u, 18, 0.6f, true);
                _game.MakeupBuffer.PaintSegment(66, 134, 66, 134, MakeupToolType.FaceGemStamp, 0xF7A8C8u, 12, 0.9f, true);
            }),
            (StudioTab.DressUp, "04-dressup-ai-stylist.png", AppLanguage.English, () => _game.TriggerWardrobeSparkle()),
            (StudioTab.Batik, "05-batik-canting-lab.png", AppLanguage.English, () => _game.BatikBuffer.StampClassicKawung(0xF7E4C8u, 0xB87E3Cu, 0xE05A86u)),
            (StudioTab.Nusantara, "06-nusantara-journey.png", AppLanguage.Indonesian, null),
            (StudioTab.Contest, "07-runway-contest.png", AppLanguage.English, () =>
            {
                var theme = NusantaraCatalog.ContestThemes[0];
                _lastContestResult = ContestScoringService.Evaluate(_profile.ActiveLook, _profile.ActiveMakeup, theme, true);
                _game.TriggerCelebrationConfetti();
                RenderActivePanel();
            }),
            (StudioTab.Boutique, "08-dream-boutique.png", AppLanguage.English, null),
            (StudioTab.MiniGames, "09-nail-art-minigame.png", AppLanguage.English, () => { _activeMiniGameIndex = 0; }),
            (StudioTab.Photo, "10-magazine-photo-studio.png", AppLanguage.English, () =>
            {
                _game.ActiveBackdropId = "bg-borobudur";
                _game.ShowCollectorDollInPhoto = true;
                _game.CollectorDollId = "ayu";
            }),
            (StudioTab.Credits, "11-syubadubin-credits.png", AppLanguage.Indonesian, null)
        ];

        await Task.Delay(500);
        foreach (var shot in shots)
        {
            _loc.Language = shot.Lang;
            _game.IsIndonesian = _loc.IsIndonesian;
            shot.Prep?.Invoke();
            SwitchTab(shot.Tab);
            shot.Prep?.Invoke();
            RefreshHud();
            await Task.Delay(650);

            int w = Math.Max(1, (int)rootToRender.Bounds.Width);
            int h = Math.Max(1, (int)rootToRender.Bounds.Height);
            using var rtb = new RenderTargetBitmap(new PixelSize(w, h), new Vector(96, 96));
            rtb.Render(rootToRender);
            string dest = Path.Combine(outDir, shot.FileName);
            rtb.Save(dest);
            Console.WriteLine($"[Captured] {dest}");
        }
    }

    public void Dispose()
    {
        SaveProgressQuietly();
        _audio.Dispose();
        _game.Dispose();
        _assetCache.Dispose();
    }
}
