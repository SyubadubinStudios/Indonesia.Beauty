using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using IndonesianBeauty.UI.Theme;
using IndonesianBeauty.Core.Data;
using IndonesianBeauty.Core.Models;
using IndonesianBeauty.Core.Services;
using IndonesianBeauty.Engine;

namespace IndonesianBeauty.UI;

public sealed partial class MainStudioView
{
    private sealed class MemoryCardState
    {
        public string PairKey { get; init; } = "";
        public string LabelEn { get; init; } = "";
        public string LabelId { get; init; } = "";
        public uint ColorHex { get; init; }
        public bool Flipped { get; set; }
        public bool Matched { get; set; }
    }

    // ------------------------------------------------------------------ 9. MY DREAM BOUTIQUE

    private Control BuildBoutiquePanel()
    {
        var stack = new StackPanel { Spacing = 12 };
        stack.Children.Add(CoutureTheme.EyebrowBadge($"{_loc.Pick("MY DREAM BOUTIQUE", "BUTIK IMPIANKU")}  ·  {_profile.ClientsServed} {_loc.Pick("CLIENTS", "PELANGGAN")}"));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Boutique & Salon Management", "Manajemen Butik & Salon"), 24));

        // Active Client Styling Brief
        var client = NusantaraCatalog.ClientBriefs[_activeClientIndex % NusantaraCatalog.ClientBriefs.Count];
        int facilityBonus = NusantaraCatalog.Facilities.Sum(f => _profile.FacilityLevels.GetValueOrDefault(f.Id) * f.CoinsBonusPerClient);

        var clientCard = new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceSoft),
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(14, 12),
            Child = new StackPanel
            {
                Spacing = 6,
                Children =
                {
                    CoutureTheme.EyebrowBadge($"{client.ClientName}  ·  {client.ClientOrigin}"),
                    CoutureTheme.BodyText($"\"{_loc.Pick(client.RequestEn, client.RequestId)}\"", 13, CoutureTheme.InkPrimary),
                    new TextBlock
                    {
                        Text = _loc.Pick($"Reward: {client.RewardCoins + facilityBonus} Coins (includes +{facilityBonus} salon bonus)", $"Hadiah: {client.RewardCoins + facilityBonus} Koin (termasuk +{facilityBonus} bonus salon)"),
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 12,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.AccentGold)
                    },
                    new WrapPanel
                    {
                        Children =
                        {
                            CoutureTheme.PrimaryPillButton(_loc.Pick("Deliver Current Look to Client", "Serahkan Gaya ke Pelanggan"), () =>
                            {
                                int score = ContestScoringService.EvaluateBoutiqueClient(_profile.ActiveLook, _profile.ActiveMakeup, client);
                                int payout = (int)Math.Round((client.RewardCoins + facilityBonus) * (0.65 + score / 150.0));
                                _profile.BeautyCoins += payout;
                                _profile.ClientsServed++;
                                _profile.AddXp(client.RewardXp);
                                _activeClientIndex = (_activeClientIndex + 1) % NusantaraCatalog.ClientBriefs.Count;
                                _boutiqueFeedback = _loc.Pick(
                                    $"{client.ClientName} loved your styling ({score}/100)! Earned +{payout} Beauty Coins.",
                                    $"{client.ClientName} sangat menyukai gayamu ({score}/100)! Dapat +{payout} Koin Cantik.");
                                _game.TriggerCelebrationConfetti();
                                _audio.PlayFanfare();
                                RefreshHud();
                                SaveProgressQuietly();
                                RenderActivePanel();
                            }),
                            CoutureTheme.SecondaryPillButton(_loc.Pick("Style in Dress-Up", "Siapkan di Studio"), () => SwitchTab(StudioTab.DressUp))
                        }
                    }
                }
            }
        };
        stack.Children.Add(clientCard);

        if (!string.IsNullOrEmpty(_boutiqueFeedback))
        {
            stack.Children.Add(new TextBlock
            {
                Text = _boutiqueFeedback,
                FontFamily = CoutureTheme.SansFont,
                FontSize = 12.5,
                FontWeight = FontWeight.Bold,
                Foreground = CoutureTheme.B(CoutureTheme.AccentMint),
                TextWrapping = TextWrapping.Wrap
            });
        }

        // All 9 Upgradeable Boutique & Salon Facilities
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("9 Boutique & Salon Wings", "9 Fasilitas Butik & Salon")));
        foreach (var fac in NusantaraCatalog.Facilities)
        {
            int lv = _profile.FacilityLevels.GetValueOrDefault(fac.Id);
            int cost = fac.BaseUpgradeCost * (lv + 1);
            bool maxed = lv >= fac.MaxLevel;

            var row = new DockPanel();
            var info = new StackPanel { Spacing = 2 };
            info.Children.Add(new TextBlock
            {
                Text = $"{_loc.Pick(fac.NameEn, fac.NameId)}  ·  Lv.{lv}/{fac.MaxLevel}",
                FontFamily = CoutureTheme.SansFont,
                FontSize = 13,
                FontWeight = FontWeight.Bold,
                Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
            });
            info.Children.Add(CoutureTheme.BodyText(_loc.Pick(fac.DescriptionEn, fac.DescriptionId), 11.5));

            var upBtn = maxed
                ? CoutureTheme.SecondaryPillButton("MAX", () => { }, active: true)
                : CoutureTheme.GoldPillButton($"{_loc.Pick("Upgrade", "Tingkatkan")} ({cost})", () =>
                {
                    if (_profile.BeautyCoins < cost)
                    {
                        ShowToast(_loc.Pick("Not enough Beauty Coins yet!", "Koin Cantik belum cukup!"));
                        return;
                    }
                    _profile.BeautyCoins -= cost;
                    _profile.FacilityLevels[fac.Id] = lv + 1;
                    _profile.AddXp(40);
                    _audio.PlaySparkle();
                    _game.TriggerWardrobeSparkle();
                    RefreshHud();
                    SaveProgressQuietly();
                    RenderActivePanel();
                });
            upBtn.VerticalAlignment = VerticalAlignment.Center;
            DockPanel.SetDock(upBtn, Dock.Right);
            row.Children.Add(upBtn);
            row.Children.Add(info);

            stack.Children.Add(new Border
            {
                Background = CoutureTheme.B(CoutureTheme.SurfaceCard),
                BorderBrush = CoutureTheme.B(CoutureTheme.Hairline),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(12, 9),
                Child = row
            });
        }

        return stack;
    }

    // ------------------------------------------------------------------ 10. CREATIVE MINI-GAMES HUB

    private Control BuildMiniGamesPanel()
    {
        var stack = new StackPanel { Spacing = 12 };
        stack.Children.Add(CoutureTheme.EyebrowBadge(_loc.Pick("CREATIVE ARCADE · BONUS COINS", "ARCADE KREATIF · BONUS KOIN")));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Fashion Mini-Games", "Mini-Game Fashion"), 24));

        var tabRow = new WrapPanel();
        var m0 = CoutureTheme.SecondaryPillButton(_loc.Pick("1. Nail Art Salon", "1. Salon Nail Art"), () =>
        {
            _activeMiniGameIndex = 0;
            _game.Mode = StageMode.NailSalon;
            _audio.PlayClick();
            RenderActivePanel();
        }, _activeMiniGameIndex == 0);
        var m1 = CoutureTheme.SecondaryPillButton(_loc.Pick("2. Color Harmony Match", "2. Padu Warna Nusantara"), () =>
        {
            _activeMiniGameIndex = 1;
            _game.Mode = StageMode.DressUpStudio;
            _audio.PlayClick();
            RenderActivePanel();
        }, _activeMiniGameIndex == 1);
        var m2 = CoutureTheme.SecondaryPillButton(_loc.Pick("3. Fashion Memory", "3. Memori Fashion"), () =>
        {
            _activeMiniGameIndex = 2;
            _game.Mode = StageMode.DressUpStudio;
            _audio.PlayClick();
            RenderActivePanel();
        }, _activeMiniGameIndex == 2);
        m0.Margin = m1.Margin = m2.Margin = new Thickness(0, 0, 6, 6);
        tabRow.Children.Add(m0);
        tabRow.Children.Add(m1);
        tabRow.Children.Add(m2);
        stack.Children.Add(tabRow);

        if (_activeMiniGameIndex == 0)
            stack.Children.Add(BuildNailArtMiniGameControls());
        else if (_activeMiniGameIndex == 1)
            stack.Children.Add(BuildColorMatchMiniGame());
        else
            stack.Children.Add(BuildMemoryMiniGame());

        return stack;
    }

    private Control BuildNailArtMiniGameControls()
    {
        var nails = _game.NailBuffer;
        var active = nails.Nails[nails.SelectedNailIndex];
        var box = new StackPanel { Spacing = 10 };

        box.Children.Add(CoutureTheme.BodyText(_loc.Pick(
            $"Nail #{nails.SelectedNailIndex + 1} selected. Click any nail on the Blitz.Net hand canvas to decorate each finger!",
            $"Kuku #{nails.SelectedNailIndex + 1} dipilih. Klik kuku mana saja di kanvas Blitz.Net untuk menghias setiap jari!"), 12.5));

        box.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Pastel Polish Shade", "Warna Kutek Pastel")));
        uint[] polishes = [0xF7B8CCu, 0xE7D4F5u, 0xF9C6B4u, 0xC6DECBu, 0x9BE0DEu, 0xE6B95Cu, 0xDF6384u, 0xFFFDF8u];
        var pWrap = new WrapPanel();
        foreach (uint c in polishes)
        {
            var sw = CoutureTheme.SwatchButton(c, active.BaseHex == c, () =>
            {
                active.BaseHex = c;
                _audio.PlaySparkle();
                RenderActivePanel();
            }, 32);
            sw.Margin = new Thickness(0, 0, 6, 6);
            pWrap.Children.Add(sw);
        }
        box.Children.Add(pWrap);

        box.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Nail Art Pattern", "Motif Hiasan Kuku")));
        var patWrap = new WrapPanel();
        foreach (var p in Enum.GetValues<NailPatternKind>())
        {
            var b = CoutureTheme.SecondaryPillButton(p.ToString(), () =>
            {
                active.Pattern = p;
                _audio.PlayClick();
                RenderActivePanel();
            }, active.Pattern == p);
            b.Margin = new Thickness(0, 0, 6, 6);
            patWrap.Children.Add(b);
        }
        box.Children.Add(patWrap);

        var modWrap = new WrapPanel();
        var gBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Glitter Shimmer", "Kilau Glitter"), () => { active.HasGlitter = !active.HasGlitter; RenderActivePanel(); }, active.HasGlitter);
        var gemBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Crystal Gem", "Permata Kristal"), () => { active.HasGem = !active.HasGem; RenderActivePanel(); }, active.HasGem);
        var applyAllBtn = CoutureTheme.GoldPillButton(_loc.Pick("Apply Style to All 5 Nails (+60 Coins)", "Terapkan ke Semua Kuku (+60 Koin)"), () =>
        {
            foreach (var n in nails.Nails)
            {
                n.BaseHex = active.BaseHex;
                n.AccentHex = active.AccentHex;
                n.Pattern = active.Pattern;
                n.HasGlitter = active.HasGlitter;
                n.HasGem = active.HasGem;
            }
            _profile.BeautyCoins += 60;
            _profile.AddXp(25);
            _game.TriggerCelebrationConfetti();
            _audio.PlayFanfare();
            RefreshHud();
            SaveProgressQuietly();
            ShowToast(_loc.Pick("Gorgeous Nail Art set completed! +60 Coins", "Set Nail Art cantik selesai! +60 Koin"));
        });
        gBtn.Margin = gemBtn.Margin = applyAllBtn.Margin = new Thickness(0, 0, 6, 6);
        modWrap.Children.Add(gBtn);
        modWrap.Children.Add(gemBtn);
        modWrap.Children.Add(applyAllBtn);
        box.Children.Add(modWrap);
        return box;
    }

    private Control BuildColorMatchMiniGame()
    {
        (string TitleEn, string TitleId, uint BaseHex, uint[] Choices, int CorrectIdx)[] rounds =
        [
            ("Sakura Kebaya + Gold Batik Harmony", "Harmoni Kebaya Sakura + Batik Emas", 0xF5AFC6u, [0xE6B95Cu, 0x39FF14u, 0x222222u], 0),
            ("Cirebon Mega Mendung Calm Clouds", "Awan Tenang Mega Mendung Cirebon", 0xA9C8E8u, [0xFF00AAu, 0xFFF8EEu, 0x334400u], 1),
            ("Aceh Pastel Mint Hijab Couture", "Hijab Mint Pastel Aceh", 0xC6DECBu, [0x00FF00u, 0xD8A84Eu, 0x1111FFu], 1),
            ("Raja Ampat Turquoise Lagoon Resort", "Laguna Biru Raja Ampat", 0x9BE0DEu, [0xF8B4C4u, 0x2A2A2Au, 0x552200u], 0)
        ];

        var r = rounds[_colorQuizIndex % rounds.Length];
        var box = new StackPanel { Spacing = 10 };
        box.Children.Add(CoutureTheme.BodyText(_loc.Pick(
            "Choose the most harmonious pastel Nusantara companion color for this couture base swatch!",
            "Pilih warna pasangan pastel Nusantara paling harmonis untuk warna dasar busana ini!"), 12.5));

        box.Children.Add(new Border
        {
            Background = CoutureTheme.B(r.BaseHex),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGold),
            BorderThickness = new Thickness(2),
            CornerRadius = new CornerRadius(16),
            Padding = new Thickness(16, 18),
            Child = new TextBlock
            {
                Text = _loc.Pick(r.TitleEn, r.TitleId),
                FontFamily = CoutureTheme.DisplayFont,
                FontSize = 17,
                FontWeight = FontWeight.SemiBold,
                Foreground = CoutureTheme.B(CoutureTheme.InkPrimary),
                HorizontalAlignment = HorizontalAlignment.Center
            }
        });

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, HorizontalAlignment = HorizontalAlignment.Center };
        for (int i = 0; i < r.Choices.Length; i++)
        {
            int idx = i;
            var btn = new Button
            {
                Width = 105,
                Height = 68,
                CornerRadius = new CornerRadius(16),
                Background = CoutureTheme.B(r.Choices[idx]),
                BorderBrush = CoutureTheme.B(CoutureTheme.InkPrimary),
                BorderThickness = new Thickness(1.5),
                Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
            };
            btn.Click += (_, _) =>
            {
                if (idx == r.CorrectIdx)
                {
                    _profile.BeautyCoins += 85;
                    _profile.AddXp(30);
                    _colorQuizIndex++;
                    _colorQuizFeedback = _loc.Pick("Perfect Harmony! +85 Beauty Coins & +30 XP!", "Harmoni Sempurna! +85 Koin Cantik & +30 XP!");
                    _game.TriggerWardrobeSparkle();
                    _audio.PlayFanfare();
                    RefreshHud();
                    SaveProgressQuietly();
                }
                else
                {
                    _colorQuizFeedback = _loc.Pick("Too sharp! Look for soft Nusantara gold, ivory, or pastel balance.", "Terlalu kontras! Cari warna emas Nusantara, gading, atau pastel lembut.");
                    _audio.PlayClick();
                }
                RenderActivePanel();
            };
            row.Children.Add(btn);
        }
        box.Children.Add(row);

        if (!string.IsNullOrEmpty(_colorQuizFeedback))
            box.Children.Add(CoutureTheme.BodyText(_colorQuizFeedback, 12.5, CoutureTheme.AccentRoseDark));

        return box;
    }

    private void InitMemoryGame()
    {
        _memoryCards.Clear();
        _memoryFirstPick = -1;
        _memoryMoves = 0;
        _memoryMatches = 0;
        _memoryLocked = false;

        (string Key, string En, string Id, uint Hex)[] pairs =
        [
            ("kebaya", "Kebaya", "Kebaya", 0xF5AFC6u),
            ("batik", "Batik", "Batik", 0xDFB164u),
            ("suntiang", "Suntiang", "Suntiang", 0xF3D478u),
            ("melati", "Melati", "Melati", 0xFFF2D6u),
            ("songket", "Songket", "Songket", 0xE7D4F5u),
            ("ulos", "Ulos", "Ulos", 0xF7B8A0u)
        ];

        var deck = new List<MemoryCardState>();
        foreach (var p in pairs)
        {
            deck.Add(new MemoryCardState { PairKey = p.Key, LabelEn = p.En, LabelId = p.Id, ColorHex = p.Hex });
            deck.Add(new MemoryCardState { PairKey = p.Key, LabelEn = p.En, LabelId = p.Id, ColorHex = p.Hex });
        }

        // Deterministic-safe Fisher-Yates shuffle
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = _rng.Next(i + 1);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }
        _memoryCards.AddRange(deck);
    }

    private Control BuildMemoryMiniGame()
    {
        var box = new StackPanel { Spacing = 10 };
        box.Children.Add(new DockPanel
        {
            Children =
            {
                CoutureTheme.BodyText(_loc.Pick($"Matches: {_memoryMatches}/6  ·  Moves: {_memoryMoves}", $"Cocok: {_memoryMatches}/6  ·  Langkah: {_memoryMoves}"), 12.5, CoutureTheme.InkPrimary),
                CoutureTheme.SecondaryPillButton(_loc.Pick("New Shuffle", "Acak Ulang"), () => { InitMemoryGame(); RenderActivePanel(); })
            }
        });

        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,8,*,8,*"),
            RowDefinitions = new RowDefinitions("62,8,62,8,62,8,62")
        };

        for (int i = 0; i < _memoryCards.Count; i++)
        {
            int idx = i;
            var card = _memoryCards[idx];
            bool faceUp = card.Flipped || card.Matched;
            var btn = new Button
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                CornerRadius = new CornerRadius(14),
                Background = CoutureTheme.B(faceUp ? Color.FromRgb((byte)((card.ColorHex >> 16) & 0xFF), (byte)((card.ColorHex >> 8) & 0xFF), (byte)(card.ColorHex & 0xFF)) : CoutureTheme.OuterBezelBg),
                BorderBrush = CoutureTheme.B(card.Matched ? CoutureTheme.AccentGoldBright : CoutureTheme.OuterBezelBorder),
                BorderThickness = new Thickness(card.Matched ? 2 : 1),
                Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand),
                Content = new TextBlock
                {
                    Text = faceUp ? _loc.Pick(card.LabelEn, card.LabelId) : "✦",
                    FontFamily = CoutureTheme.SansFont,
                    FontSize = faceUp ? 13 : 18,
                    FontWeight = FontWeight.Bold,
                    Foreground = CoutureTheme.B(faceUp ? CoutureTheme.InkPrimary : CoutureTheme.AccentRoseDark),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            btn.Click += async (_, _) =>
            {
                if (_memoryLocked || card.Flipped || card.Matched) return;
                card.Flipped = true;
                _audio.PlayClick();

                if (_memoryFirstPick < 0)
                {
                    _memoryFirstPick = idx;
                    RenderActivePanel();
                }
                else
                {
                    _memoryMoves++;
                    var first = _memoryCards[_memoryFirstPick];
                    if (first.PairKey == card.PairKey)
                    {
                        first.Matched = true;
                        card.Matched = true;
                        _memoryMatches++;
                        _memoryFirstPick = -1;
                        _audio.PlaySparkle();
                        if (_memoryMatches == 6)
                        {
                            _profile.BeautyCoins += 150;
                            _profile.FashionGems += 3;
                            _profile.AddXp(50);
                            _game.TriggerCelebrationConfetti();
                            _audio.PlayFanfare();
                            RefreshHud();
                            SaveProgressQuietly();
                            ShowToast(_loc.Pick("All 6 Nusantara pairs matched! +150 Coins & +3 Gems!", "Semua 6 pasang Nusantara cocok! +150 Koin & +3 Permata!"));
                        }
                        RenderActivePanel();
                    }
                    else
                    {
                        _memoryLocked = true;
                        RenderActivePanel();
                        await Task.Delay(550);
                        first.Flipped = false;
                        card.Flipped = false;
                        _memoryFirstPick = -1;
                        _memoryLocked = false;
                        RenderActivePanel();
                    }
                }
            };

            Grid.SetColumn(btn, (idx % 3) * 2);
            Grid.SetRow(btn, (idx / 3) * 2);
            grid.Children.Add(btn);
        }

        box.Children.Add(grid);
        return box;
    }

    // ------------------------------------------------------------------ 11. PHOTO STUDIO & INDONESIAN BEAUTY MAGAZINE

    private Control BuildPhotoPanel()
    {
        var stack = new StackPanel { Spacing = 12 };
        stack.Children.Add(CoutureTheme.EyebrowBadge(_loc.Pick("INDONESIAN BEAUTY MAGAZINE", "MAJALAH INDONESIAN BEAUTY")));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Fashion Photo Studio", "Studio Foto Majalah"), 24));
        stack.Children.Add(CoutureTheme.BodyText(_loc.Pick(
            "Frame your creation across iconic Indonesian landmarks and export a real PNG magazine cover safely via Parental Gate!",
            "Abadikan gayamu di latar ikonik Indonesia dan simpan cover majalah PNG asli dengan Gerbang Orang Tua yang aman!"), 12.5));

        // 6 Rodin Landmark Backdrops
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Indonesian Landmark Backdrops", "Latar Ikonik Nusantara")));
        var bdWrap = new WrapPanel();
        foreach (var bd in NusantaraCatalog.Backdrops)
        {
            var b = CoutureTheme.SecondaryPillButton(_loc.Pick(bd.NameEn, bd.NameId), () =>
            {
                _game.ActiveBackdropId = bd.Id;
                _audio.PlayClick();
                RenderActivePanel();
            }, _game.ActiveBackdropId == bd.Id);
            b.Margin = new Thickness(0, 0, 6, 6);
            bdWrap.Children.Add(b);
        }
        stack.Children.Add(bdWrap);

        // Model Mode: Custom Styled Doll OR Animated sprite-gen Collector Dolls
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Cover Star Mode", "Bintang Cover Majalah")));
        var starWrap = new WrapPanel();
        var customBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("My Custom Model", "Model Kreasiku"), () => { _game.ShowCollectorDollInPhoto = false; RenderActivePanel(); }, !_game.ShowCollectorDollInPhoto);
        var ayuBtn = CoutureTheme.SecondaryPillButton("Ayu (Java · Sprite-Gen)", () => { _game.ShowCollectorDollInPhoto = true; _game.CollectorDollId = "ayu"; RenderActivePanel(); }, _game.ShowCollectorDollInPhoto && _game.CollectorDollId == "ayu");
        var kiranaBtn = CoutureTheme.SecondaryPillButton("Kirana (Bali · Sprite-Gen)", () => { _game.ShowCollectorDollInPhoto = true; _game.CollectorDollId = "kirana"; RenderActivePanel(); }, _game.ShowCollectorDollInPhoto && _game.CollectorDollId == "kirana");
        var zahraBtn = CoutureTheme.SecondaryPillButton("Zahra (Aceh · Sprite-Gen)", () => { _game.ShowCollectorDollInPhoto = true; _game.CollectorDollId = "zahra"; RenderActivePanel(); }, _game.ShowCollectorDollInPhoto && _game.CollectorDollId == "zahra");
        customBtn.Margin = ayuBtn.Margin = kiranaBtn.Margin = zahraBtn.Margin = new Thickness(0, 0, 6, 6);
        starWrap.Children.Add(customBtn);
        starWrap.Children.Add(ayuBtn);
        starWrap.Children.Add(kiranaBtn);
        starWrap.Children.Add(zahraBtn);
        stack.Children.Add(starWrap);

        // Lighting Filter Presets
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Studio Lighting Filter", "Filter Pencahayaan Studio")));
        var lightWrap = new WrapPanel();
        foreach (var lp in Enum.GetValues<LightingPreset>())
        {
            var b = CoutureTheme.SecondaryPillButton(lp.ToString(), () => { _game.Lighting = lp; _audio.PlayClick(); RenderActivePanel(); }, _game.Lighting == lp);
            b.Margin = new Thickness(0, 0, 6, 6);
            lightWrap.Children.Add(b);
        }
        stack.Children.Add(lightWrap);

        // Cover Headline Presets
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Magazine Cover Headline", "Judul Utama Cover Majalah")));
        string[] headlines =
        [
            "NUSANTARA COUTURE ISSUE",
            "PRINCESS OF JAVA SPECIAL",
            "BATIK HERITAGE RUNWAY",
            "SYUBADUBIN STYLE STAR"
        ];
        var hlWrap = new WrapPanel();
        foreach (var hl in headlines)
        {
            var b = CoutureTheme.SecondaryPillButton(hl, () => { _game.MagazineHeadline = hl; _audio.PlayClick(); RenderActivePanel(); }, _game.MagazineHeadline == hl);
            b.Margin = new Thickness(0, 0, 6, 6);
            hlWrap.Children.Add(b);
        }
        stack.Children.Add(hlWrap);

        var frameToggle = CoutureTheme.SecondaryPillButton(
            _loc.Pick("Magazine Gold Masthead: ", "Bingkai Emas Majalah: ") + (_game.MagazineFrameEnabled ? "ON" : "OFF"),
            () => { _game.MagazineFrameEnabled = !_game.MagazineFrameEnabled; RenderActivePanel(); },
            _game.MagazineFrameEnabled);
        stack.Children.Add(frameToggle);

        var actions = new WrapPanel();
        var flashBtn = CoutureTheme.GoldPillButton(_loc.Pick("Snap Photoshoot Flash", "Jepret Lampu Foto"), () =>
        {
            _game.TriggerCameraFlash();
            _audio.PlayShutter();
            ShowToast(_loc.Pick("Fabulous pose captured!", "Pose memukau berhasil dijepret!"));
        });
        flashBtn.Margin = new Thickness(0, 0, 8, 8);

        var exportBtn = CoutureTheme.PrimaryPillButton(_loc.Pick("Export PNG (Parental Gate)", "Ekspor PNG (Gerbang Orang Tua)"), () => OpenParentalGateForPngExport(), CoutureTheme.IconCamera);
        exportBtn.Margin = new Thickness(0, 0, 8, 8);
        actions.Children.Add(flashBtn);
        actions.Children.Add(exportBtn);
        stack.Children.Add(actions);

        return stack;
    }

    private void OpenParentalGateForPngExport()
    {
        if (_parentalModal is not null)
            _rootOverlayGrid.Children.Remove(_parentalModal);

        var challenge = PlayerSaveService.CreateParentalGate(_rng);
        var answerBox = new TextBox
        {
            Watermark = _loc.Pick("Enter number...", "Masukkan angka..."),
            FontFamily = CoutureTheme.SansFont,
            FontSize = 14,
            CornerRadius = new CornerRadius(12)
        };
        var errorText = new TextBlock
        {
            FontFamily = CoutureTheme.SansFont,
            FontSize = 12,
            Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark),
            IsVisible = false
        };

        var card = new StackPanel { Spacing = 12, Width = 380 };
        card.Children.Add(CoutureTheme.EyebrowBadge(_loc.Pick("CHILD-SAFE PARENTAL GATE", "GERBANG AMAN ORANG TUA")));
        card.Children.Add(CoutureTheme.DisplayHeading(_loc.T("parental.title"), 21));
        card.Children.Add(CoutureTheme.BodyText(_loc.T("parental.desc"), 12.5));
        card.Children.Add(new TextBlock
        {
            Text = _loc.Pick(challenge.PromptEn, challenge.PromptId),
            FontFamily = CoutureTheme.SansFont,
            FontSize = 15,
            FontWeight = FontWeight.Bold,
            Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
        });
        card.Children.Add(answerBox);
        card.Children.Add(errorText);

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        row.Children.Add(CoutureTheme.SecondaryPillButton(_loc.T("common.close"), CloseParentalModal));
        row.Children.Add(CoutureTheme.PrimaryPillButton(_loc.Pick("Verify & Save PNG", "Verifikasi & Simpan PNG"), () =>
        {
            if (PlayerSaveService.VerifyParentalGate(challenge, answerBox.Text))
            {
                CloseParentalModal();
                string picturesDir = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                if (string.IsNullOrWhiteSpace(picturesDir)) picturesDir = AppContext.BaseDirectory;
                string outDir = Path.Combine(picturesDir, "IndonesianBeautyMagazine");
                Directory.CreateDirectory(outDir);
                string file = Path.Combine(outDir, $"IndonesianBeauty_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                _game.SaveScreenshot(file);
                _game.TriggerCameraFlash();
                _audio.PlayShutter();
                _profile.MagazineCoversSaved++;
                _profile.AddXp(35);
                RefreshHud();
                SaveProgressQuietly();
                ShowToast($"{_loc.T("parental.export.ok")} ({Path.GetFileName(file)})");
            }
            else
            {
                errorText.Text = _loc.T("parental.wrong");
                errorText.IsVisible = true;
            }
        }, CoutureTheme.IconCheck));
        card.Children.Add(row);

        _parentalModal = new Border
        {
            Background = CoutureTheme.B(Color.FromArgb(145, 43, 26, 46)),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            Child = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Child = CoutureTheme.DoubleBezel(card, new Thickness(24, 20), 26)
            }
        };
        _rootOverlayGrid.Children.Add(_parentalModal);
    }

    private void CloseParentalModal()
    {
        if (_parentalModal is null) return;
        _rootOverlayGrid.Children.Remove(_parentalModal);
        _parentalModal = null;
    }

    // ------------------------------------------------------------------ 12. SYUBADUBIN STUDIOS CREDITS & PARENTAL SETTINGS

    private Control BuildCreditsPanel()
    {
        var stack = new StackPanel { Spacing = 14 };
        stack.Children.Add(CoutureTheme.EyebrowBadge("SYUBADUBIN STUDIOS  ·  OFFICIAL CREDITS"));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Created with Heart & Nusantara Pride", "Dibuat dengan Cinta & Kebanggaan Nusantara"), 24));

        var creatorBox = new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceGoldTint),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1.5),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(16, 14),
            Child = new StackPanel
            {
                Spacing = 6,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Dibuat oleh Ariana Mischa Fadhila",
                        FontFamily = CoutureTheme.DisplayFont,
                        FontSize = 20,
                        FontWeight = FontWeight.SemiBold,
                        Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark)
                    },
                    new TextBlock
                    {
                        Text = "dari Syubadubin Studios",
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 14,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
                    },
                    CoutureTheme.BodyText(_loc.Pick(
                        "Indonesian Beauty celebrates Indonesia's diverse beauty, traditional Nusantara textiles (Batik, Songket, Ulos, Tenun Ikat, Sasirangan, Kebaya, Baju Bodo), and joyful creative expression for young stylists ages 6–15.",
                        "Indonesian Beauty merayakan keberagaman karakter, kekayaan wastra Nusantara (Batik, Songket, Ulos, Tenun Ikat, Sasirangan, Kebaya, Baju Bodo), dan ekspresi kreatif ramah anak usia 6–15 tahun."), 12.5)
                }
            }
        };
        stack.Children.Add(creatorBox);

        // Tech & Pipeline Attribution
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Technology & Art Pipeline", "Teknologi & Pipeline Seni")));
        stack.Children.Add(CoutureTheme.BodyText(
            "• Runtime: .NET 10 + Avalonia UI 11.3 + Blitz.Net 1.0 (2D Renderer, Particles & OpenAL Procedural Audio)\n" +
            "• 2D Art Assets: Rodin MCP (GPT Image Flare)\n" +
            "• Smooth Breathing Sprite Loops: sprite-gen (breathe --mode smooth)\n" +
            "• Typography: Plus Jakarta Sans (Tokotype Indonesia) & Playfair Display", 12));

        // Child-Safe Parental Controls
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Child-Friendly Parental Settings", "Pengaturan Ramah Anak & Orang Tua")));
        var limitRow = new WrapPanel();
        foreach (int mins in new[] { 30, 45, 60, 90 })
        {
            var b = CoutureTheme.SecondaryPillButton($"{mins} min / day", () =>
            {
                _profile.DailyPlayLimitMinutes = mins;
                SaveProgressQuietly();
                ShowToast(_loc.Pick($"Daily play reminder set to {mins} minutes.", $"Pengingat bermain harian diatur ke {mins} menit."));
                RenderActivePanel();
            }, _profile.DailyPlayLimitMinutes == mins);
            b.Margin = new Thickness(0, 0, 6, 6);
            limitRow.Children.Add(b);
        }
        stack.Children.Add(limitRow);

        var statsBox = new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceSoft),
            BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(14),
            Padding = new Thickness(14, 10),
            Child = CoutureTheme.BodyText(_loc.Pick(
                $"Atelier Milestones — Contests Won: {_profile.ContestsWon} · Regions Completed: {_profile.CompletedRegionIds.Count}/19 · Story Chapters: {_profile.CompletedStoryChapters.Count}/10 · Boutique Clients: {_profile.ClientsServed} · Custom Batiks: {_profile.BatikDesignsCreated} · Covers Exported: {_profile.MagazineCoversSaved}",
                $"Pencapaian Atelier — Menang Kontes: {_profile.ContestsWon} · Wilayah Selesai: {_profile.CompletedRegionIds.Count}/19 · Bab Cerita: {_profile.CompletedStoryChapters.Count}/10 · Pelanggan Butik: {_profile.ClientsServed} · Desain Batik: {_profile.BatikDesignsCreated} · Cover Majalah: {_profile.MagazineCoversSaved}"), 12)
        };
        stack.Children.Add(statsBox);

        return stack;
    }
}
