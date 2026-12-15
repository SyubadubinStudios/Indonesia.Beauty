using Blitz.Net;
using IndonesianBeauty.Core.Data;
using IndonesianBeauty.Core.Models;
using IndonesianBeauty.Core.Services;
using IndonesianBeauty.Engine;
using Xunit;

namespace IndonesianBeauty.Tests;

public sealed class IndonesianBeautyTests
{
    [Fact]
    public void Catalogs_ContainCompleteNusantaraDiversityAndContent()
    {
        Assert.Equal(12, NusantaraCatalog.Characters.Count);
        Assert.Equal(8, NusantaraCatalog.SkinTones.Count);
        Assert.Equal(19, NusantaraCatalog.Regions.Count);
        Assert.Equal(10, NusantaraCatalog.StoryChapters.Count);
        Assert.Equal(9, NusantaraCatalog.Facilities.Count);
        Assert.True(NusantaraCatalog.Wardrobe.Count >= 60);
        Assert.Equal(6, NusantaraCatalog.Backdrops.Count);

        foreach (var reg in NusantaraCatalog.Regions)
        {
            Assert.NotNull(NusantaraCatalog.FindItem(reg.RewardItemId));
            Assert.InRange(reg.CorrectOptionIndex, 0, reg.TriviaOptionsEn.Length - 1);
            Assert.Equal(reg.TriviaOptionsEn.Length, reg.TriviaOptionsId.Length);
        }
    }

    [Fact]
    public void ContestScoring_IsFairAndIndependentOfPhysicalAppearance()
    {
        var theme = NusantaraCatalog.ContestThemes[0];
        var look = new EquippedLook
        {
            TopId = "top-kebaya-sakura",
            BottomId = "bottom-batik-parang",
            HeadwearId = "head-melati-crown",
            JewelryId = "jewel-pearl-bros",
            AuraEffectId = "aura-melati-petals",
            PrimaryOutfitHex = 0xF5AFC6u,
            SecondaryOutfitHex = 0xDFB164u,
            OutfitPattern = FabricPatternType.BatikParang,
            UseCustomBatikOnGarment = true
        };
        var makeup = new MakeupState
        {
            SkinPrepped = true,
            EyeshadowIntensity = 0.7f,
            BlushIntensity = 0.6f,
            LipstickIntensity = 0.8f,
            LipGloss = true,
            EyeGlitter = true,
            CustomBrushStrokeCount = 5
        };

        var resultA = ContestScoringService.Evaluate(look, makeup, theme, hasCustomBatikPainted: true);
        var resultB = ContestScoringService.Evaluate(look.Clone(), makeup.Clone(), theme, hasCustomBatikPainted: true);

        Assert.Equal(resultA.TotalScore, resultB.TotalScore);
        Assert.InRange(resultA.TotalScore, 75, 100);
        Assert.InRange(resultA.Stars, 4, 5);
        Assert.True(resultA.CoinsEarned > 0);
        Assert.True(resultA.GemsEarned > 0);
    }

    [Fact]
    public void AiFashionStylist_ProducesActionableAdviceAndInspiration()
    {
        var profile = PlayerSaveService.CreateDefaultProfile();
        var theme = NusantaraCatalog.ContestThemes[1];

        var before = AiFashionStylist.Analyze(profile.ActiveLook, profile.ActiveMakeup, theme);
        Assert.False(string.IsNullOrWhiteSpace(before.TipEn));
        Assert.False(string.IsNullOrWhiteSpace(before.TipId));
        Assert.InRange(before.ColorHarmonyScore, 50, 100);

        AiFashionStylist.ApplyInspiration(profile.ActiveLook, profile.ActiveMakeup, theme, profile.UnlockedItemIds, new Random(7));
        var after = AiFashionStylist.Analyze(profile.ActiveLook, profile.ActiveMakeup, theme);
        Assert.InRange(after.EstimatedThemeMatch, 50, 100);
    }

    [Fact]
    public void PlayerProgression_AdvancesLevelsAndRankTitlesAcrossAllTiers()
    {
        var profile = new PlayerProfile { Level = 1, Xp = 0 };
        Assert.Equal("Fashion Beginner", PlayerProfile.GetRankTitle(1, indonesian: false));
        Assert.Equal("Indonesian Fashion Icon", PlayerProfile.GetRankTitle(100, indonesian: false));
        Assert.Equal("Ikon Fashion Indonesia", PlayerProfile.GetRankTitle(100, indonesian: true));

        bool leveled = profile.AddXp(500);
        Assert.True(leveled);
        Assert.True(profile.Level > 1);
    }

    [Fact]
    public void SaveService_RoundTripsProfileAndVerifiesParentalGate()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"ib-test-{Guid.NewGuid():N}.json");
        try
        {
            var svc = new PlayerSaveService(tempFile);
            var profile = svc.LoadOrCreateDefault();
            profile.BeautyCoins = 2345;
            profile.CompletedRegionIds.Add("bali");
            svc.Save(profile);

            var reloaded = svc.LoadOrCreateDefault();
            Assert.Equal(2345, reloaded.BeautyCoins);
            Assert.Contains("bali", reloaded.CompletedRegionIds);

            var gate = PlayerSaveService.CreateParentalGate(new Random(42));
            Assert.True(PlayerSaveService.VerifyParentalGate(gate, gate.ExpectedAnswer.ToString()));
            Assert.False(PlayerSaveService.VerifyParentalGate(gate, (gate.ExpectedAnswer + 1).ToString()));
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }

    [Fact]
    public void MakeupAndBatikBuffers_PaintAndUndoCleanly()
    {
        var makeup = new MakeupCanvasBuffer();
        makeup.BeginStrokeSnapshot();
        makeup.PaintSegment(80, 100, 110, 110, MakeupToolType.EyeshadowBrush, 0xE6B96Bu, 12f, 0.7f, mirrorSymmetry: true);
        Assert.True(makeup.StrokeCount > 0);
        Assert.True(makeup.CanUndo);
        Assert.Contains(makeup.Texture.Pixels, p => (p >> 24) > 0);

        Assert.True(makeup.Undo());
        Assert.All(makeup.Texture.Pixels, p => Assert.Equal(0u, p));

        var batik = new BatikCanvasBuffer();
        int v0 = batik.Version;
        batik.PaintCantingStroke(30, 30, 120, 120, 0xDF6384u, 6f, BatikSymmetryMode.KawungFourWay);
        Assert.True(batik.HasUserArtwork);
        Assert.True(batik.Version > v0);
    }

    [Fact]
    public void BlitzNetGame_RendersEveryStageModeHeadlesslyWithoutError()
    {
        var profile = PlayerSaveService.CreateDefaultProfile();
        using var game = new IndonesianBeautyGame(profile);

        foreach (var mode in Enum.GetValues<StageMode>())
        {
            game.Mode = mode;
            game.Tick(1f / 60f);
            game.Tick(1f / 60f);
        }

        Assert.Equal(IndonesianBeautyGame.StageWidth, game.Framebuffer.Width);
        Assert.Equal(IndonesianBeautyGame.StageHeight, game.Framebuffer.Height);
        Assert.Contains(game.Framebuffer.Pixels, p => p != 0);
    }
}
