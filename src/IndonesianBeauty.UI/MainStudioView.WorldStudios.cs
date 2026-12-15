using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using IndonesianBeauty.UI.Theme;
using IndonesianBeauty.Core.Data;
using IndonesianBeauty.Core.Models;
using IndonesianBeauty.Core.Services;

namespace IndonesianBeauty.UI;

public sealed partial class MainStudioView
{
    // ------------------------------------------------------------------ 5. BATIK & FASHION DESIGNER LAB

    private Control BuildBatikPanel()
    {
        var stack = new StackPanel { Spacing = 12 };
        stack.Children.Add(CoutureTheme.EyebrowBadge(_loc.Pick("CANTING BATIK & TENUN STUDIO", "STUDIO DESAIN BATIK CANTING")));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Living Batik Designer", "Desainer Batik Hidup"), 24));
        stack.Children.Add(CoutureTheme.BodyText(_loc.Pick(
            "Draw directly on the cloth frame on the left using Nusantara symmetry guides—and watch your hand-crafted fabric wrap live onto your model!",
            "Lukis langsung di bingkai kain sebelah kiri dengan panduan simetri Nusantara—dan lihat kain kreasimu langsung dikenakan model secara live!"), 12.5));

        // Symmetry Modes
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Canting Symmetry Mode", "Mode Simetri Canting")));
        var symWrap = new WrapPanel();
        (BatikSymmetryMode Mode, string En, string Id)[] modes =
        [
            (BatikSymmetryMode.KawungFourWay, "Kawung 4-Way", "Kawung 4-Arah"),
            (BatikSymmetryMode.DiagonalParang, "Parang Diagonal", "Parang Diagonal"),
            (BatikSymmetryMode.SongketTile, "Songket Grid", "Tenun Songket"),
            (BatikSymmetryMode.MirrorHorizontal, "Mirror", "Cermin"),
            (BatikSymmetryMode.Freehand, "Freehand", "Bebas")
        ];
        foreach (var m in modes)
        {
            var b = CoutureTheme.SecondaryPillButton(_loc.Pick(m.En, m.Id), () =>
            {
                _game.ActiveBatikSymmetry = m.Mode;
                _audio.PlayClick();
                RenderActivePanel();
            }, _game.ActiveBatikSymmetry == m.Mode);
            b.Margin = new Thickness(0, 0, 6, 6);
            symWrap.Children.Add(b);
        }
        stack.Children.Add(symWrap);

        // Traditional Natural Indonesian Dyes
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Canting Wax & Natural Dyes", "Warna Malam & Pewarna Alami")));
        uint[] dyes =
        [
            0xB87E3Cu, // Soga Jawa
            0x3E5D8Au, // Nila Indigo
            0xDF6384u, // Kesumba Sakura
            0xE6B95Cu, // Kunyit Emas
            0x5E9B84u, // Daun Suji
            0x9A6EC2u, // Sasirangan Lavender
            0xFFFDF5u, // Malam Gading
            0x4A2B26u  // Kayu Manis
        ];
        var dyeWrap = new WrapPanel();
        foreach (uint d in dyes)
        {
            var sw = CoutureTheme.SwatchButton(d, _game.ActiveBatikColorHex == d, () =>
            {
                _game.ActiveBatikColorHex = d;
                _audio.PlayClick();
                RenderActivePanel();
            }, 34);
            sw.Margin = new Thickness(0, 0, 6, 6);
            dyeWrap.Children.Add(sw);
        }
        stack.Children.Add(dyeWrap);

        // Base Cloth Dye
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Base Fabric Dye", "Warna Dasar Kain")));
        uint[] bases = [0xF7E4C8u, 0xFCE2ECu, 0xE6F1FAu, 0xEDE2F8u, 0xE3F3EAu, 0x2F2336u];
        var baseWrap = new WrapPanel();
        foreach (uint bhex in bases)
        {
            var sw = CoutureTheme.SwatchButton(bhex, _game.BatikBuffer.BaseDyeHex == bhex, () =>
            {
                _game.BatikBuffer.FillBaseDye(bhex);
                _game.InvalidateDoll();
                _audio.PlaySparkle();
                RenderActivePanel();
            }, 30);
            sw.Margin = new Thickness(0, 0, 6, 6);
            baseWrap.Children.Add(sw);
        }
        stack.Children.Add(baseWrap);

        // Instant Nusantara Heritage Stamps
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Heritage Pattern Stamps", "Stempel Motif Warisan")));
        var stampWrap = new WrapPanel();
        var s1 = CoutureTheme.SecondaryPillButton("Batik Kawung", () => { _game.BatikBuffer.StampClassicKawung(0xF7E4C8u, 0xB87E3Cu, 0xDF6384u); _game.InvalidateDoll(); _audio.PlaySparkle(); });
        var s2 = CoutureTheme.SecondaryPillButton("Batik Parang", () => { _game.BatikBuffer.StampParangWaves(0xF6E5C6u, 0x9E6B32u, 0xE6B95Cu); _game.InvalidateDoll(); _audio.PlaySparkle(); });
        var s3 = CoutureTheme.SecondaryPillButton("Mega Mendung", () => { _game.BatikBuffer.StampMegaMendung(0xE8F2FCu, 0x5682B8u, 0xFFFDF8u); _game.InvalidateDoll(); _audio.PlaySparkle(); });
        var s4 = CoutureTheme.SecondaryPillButton("Songket Emas", () => { _game.BatikBuffer.StampSongketGold(0xFBE4ECu, 0xD9A443u, 0xE05A86u); _game.InvalidateDoll(); _audio.PlaySparkle(); });
        s1.Margin = s2.Margin = s3.Margin = s4.Margin = new Thickness(0, 0, 6, 6);
        stampWrap.Children.Add(s1);
        stampWrap.Children.Add(s2);
        stampWrap.Children.Add(s3);
        stampWrap.Children.Add(s4);
        stack.Children.Add(stampWrap);

        var brushSlider = new Slider { Minimum = 3, Maximum = 16, Value = _game.ActiveBatikBrushRadius };
        brushSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == Slider.ValueProperty)
                _game.ActiveBatikBrushRadius = (float)brushSlider.Value;
        };
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Canting Spout Width", "Ketebalan Ujung Canting")));
        stack.Children.Add(brushSlider);

        var wearBtn = CoutureTheme.PrimaryPillButton(_loc.Pick("Wear My Batik in Dress-Up Studio", "Kenakan Batik Kreasiku Sekarang"), () =>
        {
            _profile.ActiveLook.UseCustomBatikOnGarment = true;
            _profile.BatikDesignsCreated++;
            _profile.AddXp(25);
            _game.TriggerWardrobeSparkle();
            _audio.PlayFanfare();
            RefreshHud();
            SaveProgressQuietly();
            ShowToast(_loc.Pick("Custom Batik applied to your outfit! +25 XP", "Batik kreasimu langsung dipakai di busana! +25 XP"));
            SwitchTab(StudioTab.DressUp);
        }, CoutureTheme.IconSparkle);
        stack.Children.Add(wearBtn);

        return stack;
    }

    // ------------------------------------------------------------------ 6. NUSANTARA FASHION JOURNEY (19 REGIONS)

    private Control BuildNusantaraPanel()
    {
        var stack = new StackPanel { Spacing = 12 };
        int done = _profile.CompletedRegionIds.Count;
        stack.Children.Add(CoutureTheme.EyebrowBadge($"{_loc.Pick("ARCHIPELAGO HERITAGE", "JELAJAH NUSANTARA")}  ·  {done}/19"));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Nusantara Fashion Journey", "Jelajah Fashion Nusantara"), 24));

        // Interactive 19-Region Archipelago Pin Map
        var mapCanvas = new Canvas { Height = 165 };
        var mapFrame = new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#EAF6F6"), 0),
                    new GradientStop(Color.Parse("#FBEBF2"), 1)
                }
            },
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(8),
            Child = mapCanvas
        };

        const double mapW = 480;
        const double mapH = 148;
        // Soft watercolor pastel archipelago silhouettes (Sumatra, Java, Bali-NTT, Kalimantan, Sulawesi, Maluku, Papua)
        (double X, double Y, double W, double H, double Angle)[] islands =
        [
            (22, 32, 105, 36, 36),   // Sumatra
            (132, 106, 118, 22, 6),  // Java
            (256, 118, 92, 16, 4),   // Bali & Nusa Tenggara
            (184, 52, 82, 54, -8),   // Kalimantan
            (282, 56, 52, 46, 15),   // Sulawesi
            (354, 72, 36, 26, -12),  // Maluku
            (394, 68, 78, 42, 10)    // Papua
        ];
        foreach (var isl in islands)
        {
            var shape = new Border
            {
                Width = isl.W,
                Height = isl.H,
                CornerRadius = new CornerRadius(999),
                Background = CoutureTheme.B(Color.FromArgb(145, 194, 227, 212)),
                BorderBrush = CoutureTheme.B(Color.FromArgb(120, 126, 181, 155)),
                BorderThickness = new Thickness(1),
                RenderTransform = new RotateTransform(isl.Angle)
            };
            Canvas.SetLeft(shape, isl.X);
            Canvas.SetTop(shape, isl.Y);
            mapCanvas.Children.Add(shape);
        }
        foreach (var reg in NusantaraCatalog.Regions)
        {
            bool sel = reg.Id == _selectedRegionId;
            bool completed = _profile.CompletedRegionIds.Contains(reg.Id);
            var pin = new Button
            {
                Width = sel ? 20 : 14,
                Height = sel ? 20 : 14,
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(0),
                Background = CoutureTheme.B(completed ? CoutureTheme.AccentGoldBright : (sel ? CoutureTheme.AccentRose : Color.Parse("#FFFFFF"))),
                BorderBrush = CoutureTheme.B(sel ? CoutureTheme.InkPrimary : CoutureTheme.AccentRoseDark),
                BorderThickness = new Thickness(sel ? 2.2 : 1.5),
                Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
            };
            ToolTip.SetTip(pin, reg.Name);
            pin.Click += (_, _) =>
            {
                _selectedRegionId = reg.Id;
                _triviaFeedback = null;
                _game.ActiveBackdropId = reg.BackdropId;
                _audio.PlayClick();
                RenderActivePanel();
            };
            Canvas.SetLeft(pin, reg.MapX * (mapW - 28) + 6);
            Canvas.SetTop(pin, reg.MapY * (mapH - 22) + 4);
            mapCanvas.Children.Add(pin);
        }
        stack.Children.Add(mapFrame);

        // Region pills selector
        var pills = new WrapPanel();
        foreach (var reg in NusantaraCatalog.Regions)
        {
            bool sel = reg.Id == _selectedRegionId;
            bool completed = _profile.CompletedRegionIds.Contains(reg.Id);
            string label = completed ? $"{reg.Name} ✓" : reg.Name;
            var b = CoutureTheme.SecondaryPillButton(label, () =>
            {
                _selectedRegionId = reg.Id;
                _triviaFeedback = null;
                _game.ActiveBackdropId = reg.BackdropId;
                _audio.PlayClick();
                RenderActivePanel();
            }, sel);
            b.Margin = new Thickness(0, 0, 5, 5);
            pills.Children.Add(b);
        }
        stack.Children.Add(pills);

        // Selected Region Cultural Card + Interactive Trivia Quiz
        var active = NusantaraCatalog.Regions.FirstOrDefault(r => r.Id == _selectedRegionId) ?? NusantaraCatalog.Regions[0];
        bool isDone = _profile.CompletedRegionIds.Contains(active.Id);

        var cardBody = new StackPanel { Spacing = 8 };
        cardBody.Children.Add(CoutureTheme.EyebrowBadge(_loc.Pick(active.IslandGroupEn, active.IslandGroupId), Color.Parse("#6E4810"), Color.Parse("#FAECC8")));
        cardBody.Children.Add(CoutureTheme.DisplayHeading(active.Name, 20));
        cardBody.Children.Add(new TextBlock
        {
            Text = _loc.Pick(active.SignatureOutfitEn, active.SignatureOutfitId),
            FontFamily = CoutureTheme.SansFont,
            FontSize = 13,
            FontWeight = FontWeight.Bold,
            Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark)
        });
        cardBody.Children.Add(CoutureTheme.BodyText(_loc.Pick(active.CulturalFactEn, active.CulturalFactId), 12.5));

        cardBody.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Cultural Quiz · Unlock Signature Treasure", "Kuis Budaya · Buka Koleksi Daerah")));
        cardBody.Children.Add(new TextBlock
        {
            Text = _loc.Pick(active.TriviaQuestionEn, active.TriviaQuestionId),
            FontFamily = CoutureTheme.SansFont,
            FontSize = 12.5,
            FontWeight = FontWeight.SemiBold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
            TextWrapping = TextWrapping.Wrap
        });

        var options = _loc.IsIndonesian ? active.TriviaOptionsId : active.TriviaOptionsEn;
        for (int i = 0; i < options.Length; i++)
        {
            int idx = i;
            var optBtn = CoutureTheme.SecondaryPillButton(options[idx], () =>
            {
                if (idx == active.CorrectOptionIndex)
                {
                    bool firstTime = _profile.CompletedRegionIds.Add(active.Id);
                    _profile.UnlockedItemIds.Add(active.RewardItemId);
                    var rewardItem = NusantaraCatalog.FindItem(active.RewardItemId);
                    if (rewardItem is not null) EquipItem(rewardItem);

                    if (firstTime)
                    {
                        _profile.BeautyCoins += active.RewardCoins;
                        _profile.AddXp(60);
                    }
                    _triviaFeedback = _loc.Pick(
                        $"Wonderful! You unlocked {active.SignatureOutfitEn} (+{active.RewardCoins} Coins)!",
                        $"Hebat sekali! Kamu membuka {active.SignatureOutfitId} (+{active.RewardCoins} Koin)!");
                    _game.TriggerCelebrationConfetti();
                    _audio.PlayFanfare();
                    RefreshHud();
                    SaveProgressQuietly();
                }
                else
                {
                    _triviaFeedback = _loc.Pick("Good try! Read the cultural story above and try again.", "Hampir benar! Baca kisah budaya di atas lalu coba lagi ya.");
                    _audio.PlayClick();
                }
                RenderActivePanel();
            }, isDone && idx == active.CorrectOptionIndex);
            optBtn.HorizontalAlignment = HorizontalAlignment.Stretch;
            cardBody.Children.Add(optBtn);
        }

        if (!string.IsNullOrEmpty(_triviaFeedback))
        {
            cardBody.Children.Add(new TextBlock
            {
                Text = _triviaFeedback,
                FontFamily = CoutureTheme.SansFont,
                FontSize = 12.5,
                FontWeight = FontWeight.Bold,
                Foreground = CoutureTheme.B(CoutureTheme.AccentMint),
                TextWrapping = TextWrapping.Wrap
            });
        }

        stack.Children.Add(new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceSoft),
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(14, 12),
            Child = cardBody
        });

        return stack;
    }

    // ------------------------------------------------------------------ 7. FASHION CONTEST & RUNWAY SHOW

    private Control BuildContestPanel()
    {
        var stack = new StackPanel { Spacing = 12 };
        stack.Children.Add(CoutureTheme.EyebrowBadge(_loc.Pick("CREATIVE JURY · NO APPEARANCE BIAS", "JURI KREATIF · RAMAH ANAK")));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Nusantara Runway Contest", "Kontes Runway Nusantara"), 24));

        // Contest selector
        var themeWrap = new WrapPanel();
        foreach (var theme in NusantaraCatalog.ContestThemes)
        {
            var b = CoutureTheme.SecondaryPillButton(_loc.Pick(theme.TitleEn, theme.TitleId), () =>
            {
                _selectedContestId = theme.Id;
                _game.ActiveBackdropId = theme.BackdropId;
                _game.TriggerRunwayEntrance();
                _audio.PlayClick();
                RenderActivePanel();
            }, theme.Id == _selectedContestId);
            b.Margin = new Thickness(0, 0, 6, 6);
            themeWrap.Children.Add(b);
        }
        stack.Children.Add(themeWrap);

        var active = NusantaraCatalog.ContestThemes.FirstOrDefault(t => t.Id == _selectedContestId) ?? NusantaraCatalog.ContestThemes[0];

        var briefCard = new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceGoldTint),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(14, 12),
            Child = new StackPanel
            {
                Spacing = 6,
                Children =
                {
                    CoutureTheme.EyebrowBadge(_loc.Pick(active.CategoryEn, active.CategoryId), Color.Parse("#6E4810"), Color.Parse("#FAECC8")),
                    new TextBlock
                    {
                        Text = _loc.Pick(active.TitleEn, active.TitleId),
                        FontFamily = CoutureTheme.DisplayFont,
                        FontSize = 18,
                        FontWeight = FontWeight.SemiBold,
                        Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
                    },
                    CoutureTheme.BodyText(_loc.Pick(active.BriefEn, active.BriefId), 12.5),
                    new TextBlock
                    {
                        Text = _loc.Pick($"Grand Prize: up to {active.RewardCoins} Coins & {active.RewardGems} Gems", $"Hadiah: hingga {active.RewardCoins} Koin & {active.RewardGems} Permata"),
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 12,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark)
                    }
                }
            }
        };
        stack.Children.Add(briefCard);

        var btnRow = new WrapPanel();
        var judgeBtn = CoutureTheme.PrimaryPillButton(_loc.Pick("Walk Runway & Judge Look", "Tampil & Nilai Penampilan"), () =>
        {
            _lastContestResult = ContestScoringService.Evaluate(_profile.ActiveLook, _profile.ActiveMakeup, active, _game.BatikBuffer.HasUserArtwork);
            _profile.BeautyCoins += _lastContestResult.CoinsEarned;
            _profile.FashionGems += _lastContestResult.GemsEarned;
            bool leveledUp = _profile.AddXp(_lastContestResult.XpEarned);
            if (_lastContestResult.TotalScore >= active.MinScoreForCrown)
                _profile.ContestsWon++;

            _game.TriggerRunwayEntrance();
            _game.TriggerCelebrationConfetti();
            _audio.PlayFanfare();
            RefreshHud();
            SaveProgressQuietly();
            ShowToast(leveledUp
                ? _loc.Pick($"Level Up! You reached Level {_profile.Level}!", $"Naik Level! Kamu mencapai Level {_profile.Level}!")
                : _loc.Pick($"Scored {_lastContestResult.TotalScore}/100! +{_lastContestResult.CoinsEarned} Coins", $"Skor {_lastContestResult.TotalScore}/100! +{_lastContestResult.CoinsEarned} Koin"));
            RenderActivePanel();
        }, CoutureTheme.IconCrown);
        judgeBtn.Margin = new Thickness(0, 0, 8, 8);

        var dressBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Adjust Outfit", "Ubah Busana"), () => SwitchTab(StudioTab.DressUp));
        dressBtn.Margin = new Thickness(0, 0, 8, 8);
        btnRow.Children.Add(judgeBtn);
        btnRow.Children.Add(dressBtn);
        stack.Children.Add(btnRow);

        // Full 6-Criteria Weighted Jury Scorecard
        if (_lastContestResult is { } r)
        {
            var scoreStack = new StackPanel { Spacing = 8 };
            scoreStack.Children.Add(new DockPanel
            {
                Children =
                {
                    new TextBlock
                    {
                        Text = _loc.T("contest.judge.title"),
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 13,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
                    },
                    new TextBlock
                    {
                        Text = $"{r.TotalScore} / 100   ({r.Stars}/5 ★)",
                        FontFamily = CoutureTheme.DisplayFont,
                        FontSize = 19,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark),
                        HorizontalAlignment = HorizontalAlignment.Right
                    }
                }
            });

            scoreStack.Children.Add(MakeScoreMeter(_loc.T("contest.criteria.theme"), r.ThemeFitScore, CoutureTheme.AccentRose));
            scoreStack.Children.Add(MakeScoreMeter(_loc.T("contest.criteria.color"), r.ColorHarmonyScore, CoutureTheme.AccentGold));
            scoreStack.Children.Add(MakeScoreMeter(_loc.T("contest.criteria.creativity"), r.CreativityScore, CoutureTheme.AccentLavender));
            scoreStack.Children.Add(MakeScoreMeter(_loc.T("contest.criteria.makeup"), r.MakeupHairScore, Color.Parse("#E37098")));
            scoreStack.Children.Add(MakeScoreMeter(_loc.T("contest.criteria.accessories"), r.AccessoriesScore, CoutureTheme.AccentMint));
            scoreStack.Children.Add(MakeScoreMeter(_loc.T("contest.criteria.culture"), r.CulturalBonusScore, Color.Parse("#C98A3A")));

            scoreStack.Children.Add(CoutureTheme.BodyText(_loc.Pick(r.JudgePraiseEn, r.JudgePraiseId), 12.5, CoutureTheme.InkPrimary));
            scoreStack.Children.Add(new TextBlock
            {
                Text = _loc.Pick($"+{r.CoinsEarned} Beauty Coins  ·  +{r.GemsEarned} Fashion Gems  ·  +{r.XpEarned} XP", $"+{r.CoinsEarned} Koin Cantik  ·  +{r.GemsEarned} Permata  ·  +{r.XpEarned} XP"),
                FontFamily = CoutureTheme.SansFont,
                FontSize = 12,
                FontWeight = FontWeight.Bold,
                Foreground = CoutureTheme.B(CoutureTheme.AccentMint)
            });

            stack.Children.Add(new Border
            {
                Background = CoutureTheme.B(CoutureTheme.SurfaceSoft),
                BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(18),
                Padding = new Thickness(14, 12),
                Child = scoreStack
            });
        }

        return stack;
    }

    private static Control MakeScoreMeter(string label, int score, Color barColor)
    {
        var row = new StackPanel { Spacing = 3 };
        row.Children.Add(new DockPanel
        {
            Children =
            {
                new TextBlock { Text = label, FontFamily = CoutureTheme.SansFont, FontSize = 11.5, FontWeight = FontWeight.Medium, Foreground = CoutureTheme.B(CoutureTheme.InkSecondary) },
                new TextBlock { Text = $"{score}%", FontFamily = CoutureTheme.SansFont, FontSize = 11.5, FontWeight = FontWeight.Bold, Foreground = CoutureTheme.B(CoutureTheme.InkPrimary), HorizontalAlignment = HorizontalAlignment.Right }
            }
        });
        row.Children.Add(new ProgressBar
        {
            Minimum = 0,
            Maximum = 100,
            Value = score,
            Height = 7,
            CornerRadius = new CornerRadius(999),
            Foreground = CoutureTheme.B(barColor),
            Background = CoutureTheme.B(CoutureTheme.OuterBezelBg)
        });
        return row;
    }

    // ------------------------------------------------------------------ 8. STORY MODE (10 CHAPTERS)

    private Control BuildStoryPanel()
    {
        var stack = new StackPanel { Spacing = 12 };
        stack.Children.Add(CoutureTheme.EyebrowBadge($"{_loc.Pick("STORY MODE", "MODE CERITA")}  ·  {_profile.CompletedStoryChapters.Count}/10"));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Journey to Indonesian Fashion Star", "Perjalanan Menjadi Bintang Fashion"), 23));

        var chapWrap = new WrapPanel();
        foreach (var ch in NusantaraCatalog.StoryChapters)
        {
            bool done = _profile.CompletedStoryChapters.Contains(ch.Number);
            string lbl = done ? $"Ch.{ch.Number} ✓" : $"Ch.{ch.Number}";
            var b = CoutureTheme.SecondaryPillButton(lbl, () =>
            {
                _selectedStoryChapter = ch.Number;
                _storyFeedback = null;
                _audio.PlayClick();
                RenderActivePanel();
            }, ch.Number == _selectedStoryChapter);
            b.Margin = new Thickness(0, 0, 5, 5);
            chapWrap.Children.Add(b);
        }
        stack.Children.Add(chapWrap);

        var chapter = NusantaraCatalog.StoryChapters.First(c => c.Number == _selectedStoryChapter);
        var storyCard = new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceGoldTint),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(16, 14),
            Child = new StackPanel
            {
                Spacing = 8,
                Children =
                {
                    CoutureTheme.EyebrowBadge($"CHAPTER {chapter.Number}  ·  {chapter.Location.ToUpperInvariant()}", Color.Parse("#6E4810"), Color.Parse("#FAECC8")),
                    CoutureTheme.DisplayHeading(_loc.Pick(chapter.TitleEn, chapter.TitleId), 20),
                    new TextBlock
                    {
                        Text = $"{chapter.MentorName}:",
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 12,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark)
                    },
                    CoutureTheme.BodyText($"\"{_loc.Pick(chapter.DialogueEn, chapter.DialogueId)}\"", 13, CoutureTheme.InkPrimary),
                    new Border
                    {
                        Background = CoutureTheme.B(CoutureTheme.SurfaceCard),
                        CornerRadius = new CornerRadius(12),
                        Padding = new Thickness(12, 8),
                        Child = CoutureTheme.BodyText(_loc.Pick("Goal: " + chapter.ObjectiveEn, "Misi: " + chapter.ObjectiveId), 12)
                    }
                }
            }
        };
        stack.Children.Add(storyCard);

        var row = new WrapPanel();
        var presentBtn = CoutureTheme.PrimaryPillButton(_loc.Pick("Present My Chapter Look", "Tampilkan Gaya Bab Ini"), () =>
        {
            var evalTheme = new ContestTheme(
                chapter.Id, chapter.TitleEn, chapter.TitleId, "Story", "Cerita",
                chapter.ObjectiveEn, chapter.ObjectiveId, chapter.RequiredTags,
                [0xF5AFC6u, 0xDFB164u], chapter.PreferredRegionId, "bg-runway-palace",
                chapter.RewardCoins, chapter.RewardGems, chapter.TargetScore);

            var res = ContestScoringService.Evaluate(_profile.ActiveLook, _profile.ActiveMakeup, evalTheme, _game.BatikBuffer.HasUserArtwork);
            if (res.TotalScore >= chapter.TargetScore)
            {
                bool first = _profile.CompletedStoryChapters.Add(chapter.Number);
                if (!string.IsNullOrEmpty(chapter.UnlockItemId))
                    _profile.UnlockedItemIds.Add(chapter.UnlockItemId);
                if (first)
                {
                    _profile.BeautyCoins += chapter.RewardCoins;
                    _profile.FashionGems += chapter.RewardGems;
                    _profile.AddXp(95);
                }
                _storyFeedback = _loc.Pick(
                    $"Chapter {chapter.Number} Cleared! Score {res.TotalScore}/{chapter.TargetScore} (+{chapter.RewardCoins} Coins, +{chapter.RewardGems} Gems)!",
                    $"Bab {chapter.Number} Selesai! Skor {res.TotalScore}/{chapter.TargetScore} (+{chapter.RewardCoins} Koin, +{chapter.RewardGems} Permata)!");
                _game.TriggerCelebrationConfetti();
                _audio.PlayFanfare();
                if (_selectedStoryChapter < 10) _selectedStoryChapter++;
                RefreshHud();
                SaveProgressQuietly();
            }
            else
            {
                _storyFeedback = _loc.Pick(
                    $"You scored {res.TotalScore} (need {chapter.TargetScore}). Visit Dress-Up & Kak Kirana AI Stylist to boost your theme match!",
                    $"Skormu {res.TotalScore} (butuh {chapter.TargetScore}). Kunjungi Studio Busana & Kak Kirana AI Stylist untuk tips!");
                _audio.PlayClick();
            }
            RenderActivePanel();
        }, CoutureTheme.IconStar);
        presentBtn.Margin = new Thickness(0, 0, 8, 8);
        var styleBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Go to Dress-Up", "Ke Studio Busana"), () => SwitchTab(StudioTab.DressUp));
        styleBtn.Margin = new Thickness(0, 0, 8, 8);
        row.Children.Add(presentBtn);
        row.Children.Add(styleBtn);
        stack.Children.Add(row);

        if (!string.IsNullOrEmpty(_storyFeedback))
        {
            stack.Children.Add(new TextBlock
            {
                Text = _storyFeedback,
                FontFamily = CoutureTheme.SansFont,
                FontSize = 12.5,
                FontWeight = FontWeight.Bold,
                Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark),
                TextWrapping = TextWrapping.Wrap
            });
        }

        return stack;
    }
}
