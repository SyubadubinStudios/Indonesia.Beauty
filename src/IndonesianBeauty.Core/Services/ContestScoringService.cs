using IndonesianBeauty.Core.Models;

namespace IndonesianBeauty.Core.Services;

public static class ContestScoringService
{
    /// <summary>
    /// Evaluates a styled character strictly on creativity, theme alignment, color harmony,
    /// makeup/haircraft, accessories, and Nusantara heritage — never physical appearance or skin tone.
    /// Weights follow GDD: Theme 30%, Color 20%, Creativity 20%, Makeup &amp; Hair 15%, Accessories 10%, Cultural Bonus 5%.
    /// </summary>
    public static ContestScoreBreakdown Evaluate(
        EquippedLook look,
        MakeupState makeup,
        ContestTheme theme,
        bool hasCustomBatikPainted = false)
    {
        var items = AiFashionStylist.EnumerateEquippedItems(look);

        // 1. Theme Alignment (30%)
        int themeFit = AiFashionStylist.EstimateThemeFit(look, theme);

        // 2. Color Harmony (20%)
        var (colorHarmony, harmonyEn, harmonyId) = AiFashionStylist.EvaluateColorHarmony(
            look.PrimaryOutfitHex,
            look.SecondaryOutfitHex,
            makeup.LipstickHex,
            makeup.EyeshadowHex);

        // 3. Creativity (20%) — layering richness, pattern use, glitter, custom Batik design
        int creativity = 58;
        if (look.OutfitPattern != FabricPatternType.Solid) creativity += 12;
        if (look.OutfitGlitter) creativity += 6;
        if (!string.IsNullOrEmpty(look.OuterwearId)) creativity += 8;
        if (!string.IsNullOrEmpty(look.AuraEffectId)) creativity += 8;
        if (look.UseCustomBatikOnGarment && hasCustomBatikPainted) creativity += 14;
        if (makeup.CustomBrushStrokeCount >= 3) creativity += 6;
        creativity = Math.Clamp(creativity, 50, 100);

        // 4. Makeup & Hair (15%)
        int makeupHair = 55;
        if (makeup.SkinPrepped) makeupHair += 8;
        if (makeup.EyeshadowIntensity >= 0.25f) makeupHair += 8;
        if (makeup.BlushIntensity >= 0.25f) makeupHair += 7;
        if (makeup.LipstickIntensity >= 0.30f) makeupHair += 7;
        if (makeup.LipGloss || makeup.EyeGlitter) makeupHair += 5;
        if (makeup.FaceGems || makeup.CustomBrushStrokeCount > 0) makeupHair += 5;
        if (look.HairOmbre || look.HairGlitter) makeupHair += 5;
        makeupHair = Math.Clamp(makeupHair, 50, 100);

        // 5. Accessories (10%)
        int accessories = 45;
        if (!string.IsNullOrEmpty(look.HeadwearId)) accessories += 20;
        if (!string.IsNullOrEmpty(look.JewelryId)) accessories += 18;
        if (!string.IsNullOrEmpty(look.HandheldId)) accessories += 17;
        accessories = Math.Clamp(accessories, 40, 100);

        // 6. Nusantara Cultural Bonus (5%)
        int culturalItems = items.Count(i => !string.IsNullOrEmpty(i.NusantaraRegionId));
        bool exactRegion = theme.BonusRegionId is not null &&
                           items.Any(i => string.Equals(i.NusantaraRegionId, theme.BonusRegionId, StringComparison.OrdinalIgnoreCase));
        int culturalBonus = Math.Clamp(50 + culturalItems * 12 + (exactRegion ? 20 : 0) + (look.UseCustomBatikOnGarment ? 15 : 0), 50, 100);

        // Exact GDD weighted sum
        double weighted =
            themeFit * 0.30 +
            colorHarmony * 0.20 +
            creativity * 0.20 +
            makeupHair * 0.15 +
            accessories * 0.10 +
            culturalBonus * 0.05;

        int total = Math.Clamp((int)Math.Round(weighted), 0, 100);
        int stars = total switch
        {
            >= 90 => 5,
            >= 80 => 4,
            >= 70 => 3,
            >= 60 => 2,
            _ => 1
        };

        float rewardScale = 0.55f + (total / 100f) * 0.70f;
        int coins = (int)Math.Round(theme.RewardCoins * rewardScale);
        int gems = total >= theme.MinScoreForCrown ? theme.RewardGems : Math.Max(2, theme.RewardGems / 2);
        int xp = 60 + total;

        var (praiseEn, praiseId) = total switch
        {
            >= 90 => (
                "Magnificent Nusantara Couture! Your color storytelling and creative details enchanted the entire hall!",
                "Couture Nusantara yang Memukau! Cerita warna dan detail kreatifmu memikat seluruh aula runway!"),
            >= 80 => (
                "Radiant & Creative! A wonderful balance of theme elegance, glowing makeup, and cultural charm.",
                "Bercahaya & Penuh Kreativitas! Perpaduan tema, riasan glowing, dan pesona budaya yang sangat indah."),
            >= 70 => (
                "Charming Stylist Flair! Your look shines warmly—try adding an extra accessory or custom Batik next time!",
                "Gaya Stylist yang Manis! Penampilanmu bersinar hangat—coba tambahkan aksesori atau Batik kreasimu lagi!"),
            _ => (
                "Brave & Imaginative Start! Visit Kak Kirana AI Stylist for tips to make your next runway look sparkle even brighter.",
                "Awal Kreatif yang Hebat! Kunjungi Kak Kirana AI Stylist untuk tips agar penampilan berikutnya makin berkilau.")
        };

        return new ContestScoreBreakdown(
            themeFit,
            colorHarmony,
            creativity,
            makeupHair,
            accessories,
            culturalBonus,
            total,
            stars,
            coins,
            gems,
            xp,
            harmonyEn,
            harmonyId,
            praiseEn,
            praiseId);
    }

    public static int EvaluateBoutiqueClient(EquippedLook look, MakeupState makeup, BoutiqueClientBrief client)
    {
        var tempTheme = new ContestTheme(
            client.Id, client.ClientName, client.ClientName, "Boutique", "Butik",
            client.RequestEn, client.RequestId, client.DesiredTags,
            [client.PreferredAccentHex, 0xE6B95Cu],
            client.PreferredRegionId, "hero-boutique", client.RewardCoins, 2, 75);

        return Evaluate(look, makeup, tempTheme).TotalScore;
    }
}
