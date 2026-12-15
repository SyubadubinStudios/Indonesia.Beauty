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
    // ------------------------------------------------------------------ 1. HOME HUB

    private Control BuildHomePanel()
    {
        var stack = new StackPanel { Spacing = 14 };
        stack.Children.Add(CoutureTheme.EyebrowBadge(_loc.T("home.eyebrow")));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.T("home.hero.title"), 28));
        stack.Children.Add(CoutureTheme.BodyText(_loc.T("home.hero.sub"), 13.5));

        var ctaRow = new WrapPanel { Orientation = Orientation.Horizontal };
        var startBtn = CoutureTheme.PrimaryPillButton(_loc.T("home.cta.start"), () => SwitchTab(StudioTab.DressUp));
        startBtn.Margin = new Thickness(0, 0, 8, 8);
        var storyBtn = CoutureTheme.GoldPillButton(_loc.T("home.cta.story"), () => SwitchTab(StudioTab.Story));
        storyBtn.Margin = new Thickness(0, 0, 8, 8);
        var contestBtn = CoutureTheme.SecondaryPillButton(_loc.T("home.cta.contest"), () => SwitchTab(StudioTab.Contest));
        contestBtn.Margin = new Thickness(0, 0, 8, 8);
        ctaRow.Children.Add(startBtn);
        ctaRow.Children.Add(storyBtn);
        ctaRow.Children.Add(contestBtn);
        stack.Children.Add(ctaRow);

        // Quick-launch Studio Cards (Asymmetric 2-column Bento!)
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Explore Creative Studios", "Jelajahi Studio Kreatif")));
        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,10,*"),
            RowDefinitions = new RowDefinitions("Auto,10,Auto,10,Auto")
        };

        void AddCard(int col, int row, string titleEn, string titleId, string subEn, string subId, StudioTab target, Color tint)
        {
            var inner = new StackPanel { Spacing = 4 };
            inner.Children.Add(new TextBlock
            {
                Text = _loc.Pick(titleEn, titleId),
                FontFamily = CoutureTheme.SansFont,
                FontSize = 13.5,
                FontWeight = FontWeight.Bold,
                Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
            });
            inner.Children.Add(CoutureTheme.BodyText(_loc.Pick(subEn, subId), 11.5));

            var btn = new Button
            {
                Background = CoutureTheme.B(tint),
                BorderBrush = CoutureTheme.B(CoutureTheme.OuterBezelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Padding = new Thickness(14, 12),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand),
                Content = inner
            };
            btn.Click += (_, _) => SwitchTab(target);
            Grid.SetColumn(btn, col);
            Grid.SetRow(btn, row);
            grid.Children.Add(btn);
        }

        AddCard(0, 0, "Makeup Mirror", "Studio Makeup", "Live brush, eyeshadow, blush & gems", "Kuas interaktif, eyeshadow, blush & permata", StudioTab.Makeup, CoutureTheme.SurfaceSoft);
        AddCard(2, 0, "Batik Canting Lab", "Lab Batik Canting", "Draw custom Batik & wear it live!", "Lukis Batik kreasimu & langsung pakai!", StudioTab.Batik, CoutureTheme.SurfaceGoldTint);
        AddCard(0, 2, "Nusantara Journey", "Jelajah Nusantara", "19 regions from Aceh to Papua", "19 wilayah budaya dari Aceh ke Papua", StudioTab.Nusantara, Color.Parse("#F3F8F5"));
        AddCard(2, 2, "My Dream Boutique", "Butik Impianku", "Serve clients & upgrade 9 salons", "Layani pelanggan & upgrade 9 salon", StudioTab.Boutique, Color.Parse("#F6F1FB"));
        AddCard(0, 4, "Mini-Games Arcade", "Mini-Game Seru", "Nail Art, Color Match & Memory", "Nail Art, Padu Warna & Memori", StudioTab.MiniGames, CoutureTheme.SurfaceSoft);
        AddCard(2, 4, "Beauty Magazine", "Majalah Foto", "6 landmarks & real PNG export", "6 latar Indonesia & ekspor PNG", StudioTab.Photo, CoutureTheme.SurfaceGoldTint);

        stack.Children.Add(grid);

        // Creator highlight pill
        var creditCard = new Border
        {
            Background = CoutureTheme.B(CoutureTheme.SurfaceGoldTint),
            BorderBrush = CoutureTheme.B(CoutureTheme.AccentGoldBright),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(16),
            Padding = new Thickness(14, 12),
            Child = new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    new TextBlock
                    {
                        Text = _loc.T("app.credits.short"),
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 12.5,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
                    },
                    CoutureTheme.BodyText(_loc.Pick(
                        "Child-friendly fashion studio: creativity & cultural pride are celebrated — never skin tone or appearance standards.",
                        "Studio fashion ramah anak: penilaian berdasarkan kreativitas & cinta budaya Nusantara, bukan standar fisik."), 11.5)
                }
            }
        };
        stack.Children.Add(creditCard);

        return stack;
    }

    // ------------------------------------------------------------------ 2. CHARACTER CREATOR

    private Control BuildCharacterPanel()
    {
        var ch = _profile.ActiveCharacter;
        var stack = new StackPanel { Spacing = 12 };
        stack.Children.Add(CoutureTheme.EyebrowBadge(_loc.Pick("12 NUSANTARA MODELS", "12 MODEL NUSANTARA")));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Character Creator", "Kreator Karakter"), 24));
        stack.Children.Add(CoutureTheme.BodyText(_loc.Pick(
            "Celebrate Indonesia's rich diversity! Choose a regional muse and personalize skin tone, face shape, eyes, expressions, and pose.",
            "Rayakan keberagaman Indonesia! Pilih model inspirasi daerah dan kustomisasi warna kulit, wajah, mata, ekspresi, serta pose."), 12.5));

        // 12 Regional Models
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Regional Muse Presets", "Pilihan Model Daerah")));
        var modelWrap = new WrapPanel();
        foreach (var preset in NusantaraCatalog.Characters)
        {
            bool active = string.Equals(ch.PresetId, preset.Id, StringComparison.OrdinalIgnoreCase);
            var btn = CoutureTheme.SecondaryPillButton($"{preset.Name} · {_loc.Pick(preset.RegionEn, preset.RegionId)}", () =>
            {
                ApplyCharacterPreset(preset);
                _game.TriggerWardrobeSparkle();
                _audio.PlaySparkle();
                RenderActivePanel();
            }, active);
            btn.Margin = new Thickness(0, 0, 6, 6);
            modelWrap.Children.Add(btn);
        }
        stack.Children.Add(modelWrap);

        // 8 Inclusive Skin Tones
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Skin Tone Palette", "Warna Kulit Nusantara")));
        var skinWrap = new WrapPanel();
        foreach (var tone in NusantaraCatalog.SkinTones)
        {
            var sw = CoutureTheme.SwatchButton(tone.BaseHex, ch.SkinToneId == tone.Id, () =>
            {
                ch.SkinToneId = tone.Id;
                _game.InvalidateDoll();
                _audio.PlayClick();
                RenderActivePanel();
            }, size: 34);
            ToolTip.SetTip(sw, _loc.Pick(tone.NameEn, tone.NameId));
            sw.Margin = new Thickness(0, 0, 6, 6);
            skinWrap.Children.Add(sw);
        }
        stack.Children.Add(skinWrap);

        // Face Shape
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Face Shape", "Bentuk Wajah")));
        var faceWrap = new WrapPanel();
        foreach (var fs in Enum.GetValues<FaceShape>())
        {
            var b = CoutureTheme.SecondaryPillButton(fs.ToString(), () =>
            {
                ch.FaceShape = fs;
                _game.InvalidateDoll();
                _audio.PlayClick();
                RenderActivePanel();
            }, ch.FaceShape == fs);
            b.Margin = new Thickness(0, 0, 6, 6);
            faceWrap.Children.Add(b);
        }
        stack.Children.Add(faceWrap);

        // Eye Shape & Eye Color
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Eye Style & Color", "Bentuk & Warna Mata")));
        var eyeWrap = new WrapPanel();
        foreach (var es in Enum.GetValues<EyeShape>())
        {
            var b = CoutureTheme.SecondaryPillButton(es.ToString(), () =>
            {
                ch.EyeShape = es;
                _game.InvalidateDoll();
                _audio.PlayClick();
                RenderActivePanel();
            }, ch.EyeShape == es);
            b.Margin = new Thickness(0, 0, 6, 6);
            eyeWrap.Children.Add(b);
        }
        stack.Children.Add(eyeWrap);

        uint[] eyeColors = [0x4E2C1Cu, 0x6E421Bu, 0x2F2438u, 0x4A6B8Au, 0x4B7D65u, 0x8E4B76u];
        var eyeColorRow = new WrapPanel();
        foreach (uint ec in eyeColors)
        {
            var sw = CoutureTheme.SwatchButton(ec, ch.EyeColorHex == ec, () =>
            {
                ch.EyeColorHex = ec;
                _game.InvalidateDoll();
                _audio.PlayClick();
                RenderActivePanel();
            });
            sw.Margin = new Thickness(0, 0, 6, 6);
            eyeColorRow.Children.Add(sw);
        }
        stack.Children.Add(eyeColorRow);

        // Expression & Pose
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Expression & Runway Pose", "Ekspresi & Pose")));
        var exprWrap = new WrapPanel();
        foreach (var ex in Enum.GetValues<ExpressionType>())
        {
            var b = CoutureTheme.SecondaryPillButton(ex.ToString(), () =>
            {
                ch.Expression = ex;
                _game.InvalidateDoll();
                _audio.PlayClick();
                RenderActivePanel();
            }, ch.Expression == ex);
            b.Margin = new Thickness(0, 0, 6, 6);
            exprWrap.Children.Add(b);
        }
        stack.Children.Add(exprWrap);

        var poseWrap = new WrapPanel();
        foreach (var po in Enum.GetValues<PoseType>())
        {
            var b = CoutureTheme.SecondaryPillButton(po.ToString(), () =>
            {
                ch.Pose = po;
                _game.TriggerWardrobeSparkle();
                _audio.PlayClick();
                RenderActivePanel();
            }, ch.Pose == po);
            b.Margin = new Thickness(0, 0, 6, 6);
            poseWrap.Children.Add(b);
        }
        stack.Children.Add(poseWrap);

        // Details toggles (Freckles, Dimples, Beauty Mark)
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Charming Facial Details", "Detail Wajah Manis")));
        var detailRow = new WrapPanel();
        var fBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Freckles", "Bintik Manis"), () => { ch.HasFreckles = !ch.HasFreckles; _game.InvalidateDoll(); RenderActivePanel(); }, ch.HasFreckles);
        var dBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Dimples", "Lesung Pipi"), () => { ch.HasDimples = !ch.HasDimples; _game.InvalidateDoll(); RenderActivePanel(); }, ch.HasDimples);
        var mBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Beauty Mark", "Tahi Lalat"), () => { ch.HasBeautyMark = !ch.HasBeautyMark; _game.InvalidateDoll(); RenderActivePanel(); }, ch.HasBeautyMark);
        fBtn.Margin = dBtn.Margin = mBtn.Margin = new Thickness(0, 0, 6, 6);
        detailRow.Children.Add(fBtn);
        detailRow.Children.Add(dBtn);
        detailRow.Children.Add(mBtn);
        stack.Children.Add(detailRow);

        var nextBtn = CoutureTheme.PrimaryPillButton(_loc.Pick("Continue to Makeup Studio", "Lanjut ke Studio Makeup"), () => SwitchTab(StudioTab.Makeup));
        nextBtn.Margin = new Thickness(0, 8, 0, 0);
        stack.Children.Add(nextBtn);
        return stack;
    }

    private void ApplyCharacterPreset(CharacterPreset p)
    {
        var ch = _profile.ActiveCharacter;
        ch.PresetId = p.Id;
        ch.DisplayName = p.Name;
        ch.RegionName = _loc.Pick(p.RegionEn, p.RegionId);
        ch.SkinToneId = p.SkinToneId;
        ch.FaceShape = p.FaceShape;
        ch.EyeShape = p.EyeShape;
        ch.EyeColorHex = p.EyeColorHex;

        var look = _profile.ActiveLook;
        look.HairId = p.DefaultHairId;
        look.HairPrimaryHex = p.DefaultHairColorHex;
        look.DressId = null;
        look.TopId = p.DefaultTopId;
        look.BottomId = p.DefaultBottomId;
        look.HeadwearId = p.DefaultHeadwearId;
        look.UseCustomBatikOnGarment = false;

        var top = NusantaraCatalog.FindItem(p.DefaultTopId);
        if (top is not null)
        {
            look.PrimaryOutfitHex = top.DefaultPrimaryHex;
            look.SecondaryOutfitHex = top.DefaultSecondaryHex;
            look.OutfitPattern = top.DefaultPattern;
        }
        _game.InvalidateDoll();
    }

    // ------------------------------------------------------------------ 3. INTERACTIVE MAKEUP STUDIO

    private Control BuildMakeupPanel()
    {
        var mk = _profile.ActiveMakeup;
        var stack = new StackPanel { Spacing = 12 };
        stack.Children.Add(CoutureTheme.EyebrowBadge(_loc.Pick("INTERACTIVE BRUSH CANVAS", "KANVAS KUAS INTERAKTIF")));
        stack.Children.Add(CoutureTheme.DisplayHeading(_loc.Pick("Makeup Studio", "Studio Makeup"), 24));
        stack.Children.Add(CoutureTheme.BodyText(_loc.Pick(
            "Drag directly across the model's face inside the glowing mirror to blend eyeshadow, blush, lipstick, glitter & face gems!",
            "Geser langsung kuas pada wajah model di cermin untuk mengaplikasikan eyeshadow, blush, lipstik, glitter & permata wajah!"), 12.5));

        // 6 GDD Makeup Stages
        var stepWrap = new WrapPanel();
        (MakeupStep Step, string En, string Id, MakeupToolType DefaultTool)[] steps =
        [
            (MakeupStep.SkinPrep, "1. Skin Prep", "1. Perawatan", MakeupToolType.FaceWashBubble),
            (MakeupStep.Foundation, "2. Foundation", "2. Foundation", MakeupToolType.FoundationBrush),
            (MakeupStep.Eyes, "3. Eyes", "3. Mata", MakeupToolType.EyeshadowBrush),
            (MakeupStep.Face, "4. Blush & Glow", "4. Pipi & Glow", MakeupToolType.BlushPuff),
            (MakeupStep.Lips, "5. Lips", "5. Bibir", MakeupToolType.LipstickBrush),
            (MakeupStep.Finishing, "6. Gems & Glitter", "6. Permata", MakeupToolType.FaceGemStamp)
        ];
        foreach (var s in steps)
        {
            var b = CoutureTheme.SecondaryPillButton(_loc.Pick(s.En, s.Id), () =>
            {
                _selectedMakeupStep = s.Step;
                _game.ActiveMakeupTool = s.DefaultTool;
                _audio.PlayClick();
                RenderActivePanel();
            }, _selectedMakeupStep == s.Step);
            b.Margin = new Thickness(0, 0, 6, 6);
            stepWrap.Children.Add(b);
        }
        stack.Children.Add(stepWrap);

        // Quick Skin Prep Spa action
        if (_selectedMakeupStep == MakeupStep.SkinPrep)
        {
            var spaBtn = CoutureTheme.GoldPillButton(_loc.Pick("Apply Virtual Face Wash & Moisture Glow", "Aplikasikan Sabun Wajah & Pelembap Glowing"), () =>
            {
                mk.SkinPrepped = true;
                mk.FoundationGlow = 0.65f;
                _game.TriggerSkinPrepBubbles();
                _game.InvalidateDoll();
                _audio.PlaySparkle();
                ShowToast(_loc.Pick("Skin prepped with dewy Nusantara glow!", "Kulit wajah segar dan siap dirias!"));
            });
            stack.Children.Add(spaBtn);
        }

        // Brush Tools
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Makeup Brush & Applicator", "Alat Kuas Makeup")));
        var toolWrap = new WrapPanel();
        (MakeupToolType Tool, string En, string Id)[] tools =
        [
            (MakeupToolType.EyeshadowBrush, "Eyeshadow", "Eyeshadow"),
            (MakeupToolType.EyelinerPen, "Eyeliner", "Eyeliner"),
            (MakeupToolType.BlushPuff, "Blush Puff", "Blush Pipi"),
            (MakeupToolType.HighlighterWand, "Highlighter", "Highlighter"),
            (MakeupToolType.LipstickBrush, "Lipstick", "Lipstik"),
            (MakeupToolType.GlitterScatter, "Glitter", "Glitter"),
            (MakeupToolType.FaceGemStamp, "Face Gem", "Permata"),
            (MakeupToolType.Eraser, "Eraser", "Hapus")
        ];
        foreach (var t in tools)
        {
            var b = CoutureTheme.SecondaryPillButton(_loc.Pick(t.En, t.Id), () =>
            {
                _game.ActiveMakeupTool = t.Tool;
                _audio.PlayClick();
                RenderActivePanel();
            }, _game.ActiveMakeupTool == t.Tool);
            b.Margin = new Thickness(0, 0, 6, 6);
            toolWrap.Children.Add(b);
        }
        stack.Children.Add(toolWrap);

        // Nusantara Beauty Color Palette
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Nusantara Cosmetic Palette", "Palet Kosmetik Nusantara")));
        uint[] palette =
        [
            0xE6B96Bu, 0xF38BA8u, 0xDF6384u, 0xC94B6Eu,
            0xF7B8A0u, 0xD2A8F2u, 0x8BC7C4u, 0xD69A58u,
            0xFFF2D6u, 0x3B232Eu
        ];
        var swWrap = new WrapPanel();
        foreach (uint c in palette)
        {
            var sw = CoutureTheme.SwatchButton(c, _game.ActiveMakeupColorHex == c, () =>
            {
                _game.ActiveMakeupColorHex = c;
                if (_selectedMakeupStep == MakeupStep.Eyes) { mk.EyeshadowHex = c; mk.EyeshadowIntensity = 0.65f; }
                else if (_selectedMakeupStep == MakeupStep.Face) { mk.BlushHex = c; mk.BlushIntensity = 0.60f; }
                else if (_selectedMakeupStep == MakeupStep.Lips) { mk.LipstickHex = c; mk.LipstickIntensity = 0.85f; }
                _game.InvalidateDoll();
                _audio.PlayClick();
                RenderActivePanel();
            }, 32);
            sw.Margin = new Thickness(0, 0, 6, 6);
            swWrap.Children.Add(sw);
        }
        stack.Children.Add(swWrap);

        // Brush Size & Mirror Symmetry Controls
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Brush Size & Finishing", "Ukuran Kuas & Finishing")));
        var sizeSlider = new Slider { Minimum = 5, Maximum = 26, Value = _game.ActiveMakeupBrushRadius };
        sizeSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == Slider.ValueProperty)
                _game.ActiveMakeupBrushRadius = (float)sizeSlider.Value;
        };
        stack.Children.Add(sizeSlider);

        var optWrap = new WrapPanel();
        var symBtn = CoutureTheme.SecondaryPillButton(
            _loc.Pick("Mirror Symmetry: ", "Simetri Cermin: ") + (_game.MakeupMirrorSymmetry ? "ON" : "OFF"),
            () => { _game.MakeupMirrorSymmetry = !_game.MakeupMirrorSymmetry; RenderActivePanel(); },
            _game.MakeupMirrorSymmetry);
        var glossBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Lip Gloss", "Lip Gloss"), () => { mk.LipGloss = !mk.LipGloss; _game.InvalidateDoll(); RenderActivePanel(); }, mk.LipGloss);
        var glitBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Eye Glitter", "Glitter Mata"), () => { mk.EyeGlitter = !mk.EyeGlitter; _game.InvalidateDoll(); RenderActivePanel(); }, mk.EyeGlitter);
        var gemBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Temple Gems", "Permata Wajah"), () => { mk.FaceGems = !mk.FaceGems; _game.InvalidateDoll(); RenderActivePanel(); }, mk.FaceGems);
        symBtn.Margin = glossBtn.Margin = glitBtn.Margin = gemBtn.Margin = new Thickness(0, 0, 6, 6);
        optWrap.Children.Add(symBtn);
        optWrap.Children.Add(glossBtn);
        optWrap.Children.Add(glitBtn);
        optWrap.Children.Add(gemBtn);
        stack.Children.Add(optWrap);

        // Undo / Clear / Challenge Preset
        var actionRow = new WrapPanel();
        var undoBtn = CoutureTheme.SecondaryPillButton(_loc.T("common.undo"), () =>
        {
            if (_game.MakeupBuffer.Undo())
            {
                _audio.PlayClick();
                ShowToast(_loc.Pick("Undid last brush stroke", "Goresan terakhir dibatalkan"));
            }
        });
        var clearBtn = CoutureTheme.SecondaryPillButton(_loc.T("common.reset"), () =>
        {
            _game.MakeupBuffer.Clear();
            mk.CustomBrushStrokeCount = 0;
            _audio.PlayClick();
            ShowToast(_loc.Pick("Fresh clean face ready!", "Wajah bersih siap dirias ulang!"));
        });
        var javaPresetBtn = CoutureTheme.GoldPillButton(_loc.Pick("Princess of Java Look", "Riasan Putri Jawa"), () =>
        {
            mk.SkinPrepped = true;
            mk.EyeshadowHex = 0xE6B96Bu;
            mk.EyeshadowIntensity = 0.72f;
            mk.BlushHex = 0xF38BA8u;
            mk.BlushIntensity = 0.58f;
            mk.LipstickHex = 0xD9587Au;
            mk.LipstickIntensity = 0.82f;
            mk.LipGloss = true;
            mk.EyeGlitter = true;
            mk.FaceGems = true;
            _game.TriggerWardrobeSparkle();
            _audio.PlaySparkle();
            RenderActivePanel();
        });
        undoBtn.Margin = clearBtn.Margin = javaPresetBtn.Margin = new Thickness(0, 0, 6, 6);
        actionRow.Children.Add(undoBtn);
        actionRow.Children.Add(clearBtn);
        actionRow.Children.Add(javaPresetBtn);
        stack.Children.Add(actionRow);

        var nextBtn = CoutureTheme.PrimaryPillButton(_loc.Pick("Style Outfit in Dress-Up", "Lanjut Pilih Busana"), () => SwitchTab(StudioTab.DressUp));
        stack.Children.Add(nextBtn);
        return stack;
    }

    // ------------------------------------------------------------------ 4. DRESS-UP & HAIR SALON + AI STYLIST

    private Control BuildDressUpPanel()
    {
        var look = _profile.ActiveLook;
        var stack = new StackPanel { Spacing = 12 };

        // Live Kak Kirana AI Fashion Stylist Advice Card!
        var activeTheme = NusantaraCatalog.ContestThemes.FirstOrDefault(t => t.Id == _selectedContestId) ?? NusantaraCatalog.ContestThemes[0];
        var advice = AiFashionStylist.Analyze(look, _profile.ActiveMakeup, activeTheme);
        var stylistCard = new Border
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
                    new DockPanel
                    {
                        Children =
                        {
                            CoutureTheme.EyebrowBadge(_loc.T("common.ai.stylist"), Color.Parse("#6E4810"), Color.Parse("#FAECC8")),
                            new TextBlock
                            {
                                Text = $"{_loc.Pick("Harmony", "Harmoni")}: {advice.ColorHarmonyScore}%",
                                FontFamily = CoutureTheme.SansFont,
                                FontSize = 11.5,
                                FontWeight = FontWeight.Bold,
                                Foreground = CoutureTheme.B(CoutureTheme.AccentRoseDark),
                                HorizontalAlignment = HorizontalAlignment.Right,
                                VerticalAlignment = VerticalAlignment.Center
                            }
                        }
                    },
                    new TextBlock
                    {
                        Text = _loc.Pick(advice.HeadlineEn, advice.HeadlineId),
                        FontFamily = CoutureTheme.SansFont,
                        FontSize = 13.5,
                        FontWeight = FontWeight.Bold,
                        Foreground = CoutureTheme.B(CoutureTheme.InkPrimary)
                    },
                    CoutureTheme.BodyText(_loc.Pick(advice.TipEn, advice.TipId), 12),
                    CoutureTheme.GoldPillButton(_loc.Pick("Inspire Me (AI Stylist)", "Beri Inspirasi Gaya (AI Stylist)"), () =>
                    {
                        AiFashionStylist.ApplyInspiration(look, _profile.ActiveMakeup, activeTheme, _profile.UnlockedItemIds, _rng);
                        _game.TriggerWardrobeSparkle();
                        _audio.PlaySparkle();
                        RenderActivePanel();
                        ShowToast(_loc.Pick("Kak Kirana styled a fresh Nusantara look!", "Kak Kirana memberi inspirasi gaya baru!"));
                    })
                }
            }
        };
        stack.Children.Add(stylistCard);

        // Layer Slot Selector (All 10 Dress-Up & Hair Salon Slots!)
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Wardrobe & Hair Layers", "Kategori Busana & Rambut")));
        var slotWrap = new WrapPanel();
        (GarmentSlot Slot, string En, string Id)[] slots =
        [
            (GarmentSlot.Hair, "Hair & Hijab", "Rambut & Hijab"),
            (GarmentSlot.Top, "Tops / Kebaya", "Atasan / Kebaya"),
            (GarmentSlot.Bottom, "Batik / Skirt", "Rok / Kain"),
            (GarmentSlot.Dress, "Full Gown", "Gaun"),
            (GarmentSlot.Outerwear, "Selendang", "Selendang"),
            (GarmentSlot.Headwear, "Crowns", "Mahkota"),
            (GarmentSlot.Jewelry, "Jewelry", "Perhiasan"),
            (GarmentSlot.Shoes, "Shoes", "Sepatu"),
            (GarmentSlot.Handheld, "Props", "Aksesori"),
            (GarmentSlot.AuraEffect, "VFX Aura", "Aura VFX")
        ];
        foreach (var s in slots)
        {
            var b = CoutureTheme.SecondaryPillButton(_loc.Pick(s.En, s.Id), () =>
            {
                _selectedWardrobeSlot = s.Slot;
                _audio.PlayClick();
                RenderActivePanel();
            }, _selectedWardrobeSlot == s.Slot);
            b.Margin = new Thickness(0, 0, 5, 5);
            slotWrap.Children.Add(b);
        }
        stack.Children.Add(slotWrap);

        // Items Grid for selected slot
        var items = NusantaraCatalog.Wardrobe.Where(i => i.Slot == _selectedWardrobeSlot).ToList();
        var itemWrap = new WrapPanel();

        // Allow removing optional slots
        if (_selectedWardrobeSlot is GarmentSlot.Outerwear or GarmentSlot.Jewelry or GarmentSlot.Headwear or GarmentSlot.Handheld or GarmentSlot.AuraEffect or GarmentSlot.Dress)
        {
            var noneBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("None", "Lepas"), () =>
            {
                ClearSlot(_selectedWardrobeSlot);
                _game.InvalidateDoll();
                _audio.PlayClick();
                RenderActivePanel();
            }, IsSlotEmpty(_selectedWardrobeSlot));
            noneBtn.Margin = new Thickness(0, 0, 6, 6);
            itemWrap.Children.Add(noneBtn);
        }

        foreach (var item in items)
        {
            bool owned = item.StartsUnlocked || _profile.UnlockedItemIds.Contains(item.Id);
            bool equipped = IsItemEquipped(item);
            string label = owned
                ? _loc.Pick(item.NameEn, item.NameId)
                : $"{_loc.Pick(item.NameEn, item.NameId)} ({item.CostCoins})";

            var btn = CoutureTheme.SecondaryPillButton(label, () =>
            {
                if (!owned)
                {
                    if (_profile.BeautyCoins < item.CostCoins)
                    {
                        ShowToast(_loc.Pick("Earn more Beauty Coins in Contest or Boutique!", "Kumpulkan Koin Cantik di Kontes atau Butik!"));
                        return;
                    }
                    _profile.BeautyCoins -= item.CostCoins;
                    _profile.UnlockedItemIds.Add(item.Id);
                    RefreshHud();
                    ShowToast(_loc.Pick($"Unlocked {item.NameEn}!", $"Berhasil membuka {item.NameId}!"));
                }
                EquipItem(item);
                _game.TriggerWardrobeSparkle();
                _audio.PlaySparkle();
                SaveProgressQuietly();
                RenderActivePanel();
            }, equipped);
            btn.Margin = new Thickness(0, 0, 6, 6);
            itemWrap.Children.Add(btn);
        }
        stack.Children.Add(itemWrap);

        // Color & Fabric Customization (Primary Color, Gold/Accent, Nusantara Pattern, Custom Batik, Glitter)
        stack.Children.Add(CoutureTheme.SectionLabel(_loc.Pick("Color, Fabric Pattern & Shimmer", "Warna, Motif Kain & Kilau")));
        uint[] fashionPalette =
        [
            0xF5AFC6u, 0xE7D4F5u, 0xF9C0A6u, 0xFFF3E2u,
            0xDFB164u, 0xC6DECBu, 0x9BE0DEu, 0xA9C8E8u,
            0xD86C8Au, 0x2F1E1Au
        ];
        var colorRow = new WrapPanel();
        foreach (uint hex in fashionPalette)
        {
            bool sel = _selectedWardrobeSlot == GarmentSlot.Hair ? look.HairPrimaryHex == hex : look.PrimaryOutfitHex == hex;
            var sw = CoutureTheme.SwatchButton(hex, sel, () =>
            {
                if (_selectedWardrobeSlot == GarmentSlot.Hair)
                    look.HairPrimaryHex = hex;
                else
                    look.PrimaryOutfitHex = hex;
                _game.TriggerWardrobeSparkle();
                _audio.PlayClick();
                RenderActivePanel();
            });
            sw.Margin = new Thickness(0, 0, 6, 6);
            colorRow.Children.Add(sw);
        }
        stack.Children.Add(colorRow);

        var modRow = new WrapPanel();
        var customBatikBtn = CoutureTheme.GoldPillButton(
            look.UseCustomBatikOnGarment
                ? _loc.Pick("Wearing My Custom Batik: ON", "Pakai Batik Kreasiku: AKTIF")
                : _loc.Pick("Wear My Custom Batik", "Pakai Batik Kreasiku"),
            () =>
            {
                look.UseCustomBatikOnGarment = !look.UseCustomBatikOnGarment;
                _game.TriggerWardrobeSparkle();
                _audio.PlaySparkle();
                RenderActivePanel();
            });
        var glitBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Glitter Shimmer", "Kilau Glitter"), () =>
        {
            look.OutfitGlitter = !look.OutfitGlitter;
            _game.InvalidateDoll();
            RenderActivePanel();
        }, look.OutfitGlitter);
        var ombreBtn = CoutureTheme.SecondaryPillButton(_loc.Pick("Hair Ombre", "Ombre Rambut"), () =>
        {
            look.HairOmbre = !look.HairOmbre;
            _game.InvalidateDoll();
            RenderActivePanel();
        }, look.HairOmbre);
        customBatikBtn.Margin = glitBtn.Margin = ombreBtn.Margin = new Thickness(0, 0, 6, 6);
        modRow.Children.Add(customBatikBtn);
        modRow.Children.Add(glitBtn);
        modRow.Children.Add(ombreBtn);
        stack.Children.Add(modRow);

        var runwayBtn = CoutureTheme.PrimaryPillButton(_loc.Pick("Walk the Nusantara Runway", "Tampil di Runway Kontes"), () => SwitchTab(StudioTab.Contest), CoutureTheme.IconCrown);
        stack.Children.Add(runwayBtn);
        return stack;
    }

    private void EquipItem(WardrobeItem item)
    {
        var look = _profile.ActiveLook;
        switch (item.Slot)
        {
            case GarmentSlot.Hair:
                look.HairId = item.Id;
                look.HairPrimaryHex = item.DefaultPrimaryHex;
                look.HairHighlightHex = item.DefaultSecondaryHex;
                break;
            case GarmentSlot.Top:
                look.DressId = null;
                look.TopId = item.Id;
                look.PrimaryOutfitHex = item.DefaultPrimaryHex;
                look.SecondaryOutfitHex = item.DefaultSecondaryHex;
                break;
            case GarmentSlot.Bottom:
                look.DressId = null;
                look.BottomId = item.Id;
                look.OutfitPattern = item.DefaultPattern;
                break;
            case GarmentSlot.Dress:
                look.DressId = item.Id;
                look.PrimaryOutfitHex = item.DefaultPrimaryHex;
                look.SecondaryOutfitHex = item.DefaultSecondaryHex;
                look.OutfitPattern = item.DefaultPattern;
                break;
            case GarmentSlot.Outerwear: look.OuterwearId = item.Id; break;
            case GarmentSlot.Shoes: look.ShoesId = item.Id; break;
            case GarmentSlot.Jewelry: look.JewelryId = item.Id; break;
            case GarmentSlot.Headwear: look.HeadwearId = item.Id; break;
            case GarmentSlot.Handheld: look.HandheldId = item.Id; break;
            case GarmentSlot.AuraEffect: look.AuraEffectId = item.Id; break;
        }
    }

    private void ClearSlot(GarmentSlot slot)
    {
        var look = _profile.ActiveLook;
        switch (slot)
        {
            case GarmentSlot.Dress: look.DressId = null; break;
            case GarmentSlot.Outerwear: look.OuterwearId = null; break;
            case GarmentSlot.Jewelry: look.JewelryId = null; break;
            case GarmentSlot.Headwear: look.HeadwearId = null; break;
            case GarmentSlot.Handheld: look.HandheldId = null; break;
            case GarmentSlot.AuraEffect: look.AuraEffectId = null; break;
        }
    }

    private bool IsSlotEmpty(GarmentSlot slot) => slot switch
    {
        GarmentSlot.Dress => string.IsNullOrEmpty(_profile.ActiveLook.DressId),
        GarmentSlot.Outerwear => string.IsNullOrEmpty(_profile.ActiveLook.OuterwearId),
        GarmentSlot.Jewelry => string.IsNullOrEmpty(_profile.ActiveLook.JewelryId),
        GarmentSlot.Headwear => string.IsNullOrEmpty(_profile.ActiveLook.HeadwearId),
        GarmentSlot.Handheld => string.IsNullOrEmpty(_profile.ActiveLook.HandheldId),
        GarmentSlot.AuraEffect => string.IsNullOrEmpty(_profile.ActiveLook.AuraEffectId),
        _ => false
    };

    private bool IsItemEquipped(WardrobeItem item) => item.Slot switch
    {
        GarmentSlot.Hair => _profile.ActiveLook.HairId == item.Id,
        GarmentSlot.Top => string.IsNullOrEmpty(_profile.ActiveLook.DressId) && _profile.ActiveLook.TopId == item.Id,
        GarmentSlot.Bottom => string.IsNullOrEmpty(_profile.ActiveLook.DressId) && _profile.ActiveLook.BottomId == item.Id,
        GarmentSlot.Dress => _profile.ActiveLook.DressId == item.Id,
        GarmentSlot.Outerwear => _profile.ActiveLook.OuterwearId == item.Id,
        GarmentSlot.Shoes => _profile.ActiveLook.ShoesId == item.Id,
        GarmentSlot.Jewelry => _profile.ActiveLook.JewelryId == item.Id,
        GarmentSlot.Headwear => _profile.ActiveLook.HeadwearId == item.Id,
        GarmentSlot.Handheld => _profile.ActiveLook.HandheldId == item.Id,
        GarmentSlot.AuraEffect => _profile.ActiveLook.AuraEffectId == item.Id,
        _ => false
    };
}
