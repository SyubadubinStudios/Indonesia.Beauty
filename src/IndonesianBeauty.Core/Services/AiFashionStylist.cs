using IndonesianBeauty.Core.Data;
using IndonesianBeauty.Core.Models;

namespace IndonesianBeauty.Core.Services;

public sealed record StylistAdvice(
    string HeadlineEn,
    string HeadlineId,
    string TipEn,
    string TipId,
    string HarmonyLabelEn,
    string HarmonyLabelId,
    int EstimatedThemeMatch,
    int ColorHarmonyScore);

public static class AiFashionStylist
{
    /// <summary>
    /// Rule-based offline AI Fashion Stylist ("Kak Kirana"):
    /// evaluates color harmony, theme fit, layering completeness, and gives joyful, encouraging suggestions.
    /// Never judges skin tone or facial structure.
    /// </summary>
    public static StylistAdvice Analyze(EquippedLook look, MakeupState makeup, ContestTheme? theme = null)
    {
        var activeTheme = theme ?? NusantaraCatalog.ContestThemes[0];
        var (harmonyScore, labelEn, labelId) = EvaluateColorHarmony(
            look.PrimaryOutfitHex,
            look.SecondaryOutfitHex,
            makeup.LipstickHex,
            makeup.EyeshadowHex);

        int themeFit = EstimateThemeFit(look, activeTheme);
        bool hasHeadwear = !string.IsNullOrEmpty(look.HeadwearId);
        bool hasJewelry = !string.IsNullOrEmpty(look.JewelryId);
        bool hasAura = !string.IsNullOrEmpty(look.AuraEffectId);

        if (look.UseCustomBatikOnGarment && themeFit >= 78)
        {
            return new StylistAdvice(
                "Original Nusantara Couturier!",
                "Desainer Couture Nusantara Sejati!",
                "Wearing your hand-painted Batik creation adds extraordinary originality and cultural heart to the runway.",
                "Mengenakan kain Batik lukisan tanganmu sendiri memberi nilai kreativitas dan sentuhan budaya yang luar biasa!",
                labelEn, labelId, themeFit, harmonyScore);
        }

        if (!hasHeadwear)
        {
            return new StylistAdvice(
                "Add a Signature Nusantara Crown",
                "Tambahkan Hiasan Kepala Nusantara",
                $"Try pairing your outfit with a Jasmine Melati garland, Bali Frangipani pin, or golden Suntiang to elevate '{activeTheme.TitleEn}'.",
                $"Coba padukan busanamu dengan ronce Melati, bunga Kamboja Bali, atau Suntiang emas untuk memaksimalkan tema '{activeTheme.TitleId}'.",
                labelEn, labelId, themeFit, harmonyScore);
        }

        if (!hasJewelry)
        {
            return new StylistAdvice(
                "A Touch of Pearl & Gold",
                "Sentuhan Mutiara & Emas",
                "A Nusantara pearl brooch or beaded necklace ties the neckline and face makeup together harmoniously.",
                "Bros mutiara Nusantara atau kalung manik akan menyatukan garis busana dan riasan wajah dengan harmonis.",
                labelEn, labelId, themeFit, harmonyScore);
        }

        if (makeup.EyeshadowIntensity < 0.25f && makeup.CustomBrushStrokeCount == 0)
        {
            return new StylistAdvice(
                "Visit the Makeup Studio",
                "Sentuhan Akhir di Studio Makeup",
                "Add soft golden eyeshadow, rosy blush, or sparkling face gems to make your model glow under the runway lights!",
                "Tambahkan eyeshadow emas lembut, blush merah muda, atau permata wajah agar modelmu bersinar di bawah sorotan runway!",
                labelEn, labelId, themeFit, harmonyScore);
        }

        if (!hasAura)
        {
            return new StylistAdvice(
                "Sprinkle Some Stage Magic",
                "Tambahkan Kilau Aura Panggung",
                "Turn on Floating Melati Petals or Nusantara Golden Fireflies in the Aura slot for breathtaking runway motion!",
                "Aktifkan Kelopak Melati Melayang atau Kunang-Kunang Emas di slot Aura agar penampilan runway makin hidup!",
                labelEn, labelId, themeFit, harmonyScore);
        }

        if (harmonyScore >= 85 && themeFit >= 80)
        {
            return new StylistAdvice(
                "Runway Showstopper!",
                "Bintang Utama Runway!",
                $"Your {labelEn.ToLowerInvariant()} palette radiates confidence and creativity for '{activeTheme.TitleEn}'. Ready for the spotlight!",
                $"Palet {labelId.ToLowerInvariant()} pilihanmu memancarkan kreativitas memukau untuk tema '{activeTheme.TitleId}'. Siap tampil bersinar!",
                labelEn, labelId, themeFit, harmonyScore);
        }

        return new StylistAdvice(
            "Creative Style Spark",
            "Percikan Gaya Kreatif",
            $"Looking lovely! To boost '{activeTheme.TitleEn}' even higher, try matching your fabric pattern or accent color with warm pastel gold.",
            $"Sudah cantik sekali! Untuk menaikkan skor '{activeTheme.TitleId}', coba selaraskan motif kain atau aksen warna dengan emas pastel hangat.",
            labelEn, labelId, themeFit, harmonyScore);
    }

    /// <summary>
    /// Applies a tasteful, curated creative styling suggestion using only unlocked items.
    /// </summary>
    public static void ApplyInspiration(EquippedLook look, MakeupState makeup, ContestTheme theme, IReadOnlySet<string> unlockedIds, Random rng)
    {
        WardrobeItem? PickBest(GarmentSlot slot)
        {
            WardrobeItem? best = null;
            int bestScore = -1;
            foreach (var item in NusantaraCatalog.Wardrobe)
            {
                if (item.Slot != slot) continue;
                if (!item.StartsUnlocked && !unlockedIds.Contains(item.Id)) continue;

                int score = PopCount((int)(item.Tags & theme.TargetTags)) * 10;
                if (theme.BonusRegionId is not null && string.Equals(item.NusantaraRegionId, theme.BonusRegionId, StringComparison.OrdinalIgnoreCase))
                    score += 15;
                score += rng.Next(0, 7);

                if (score > bestScore)
                {
                    bestScore = score;
                    best = item;
                }
            }
            return best;
        }

        bool useDress = (theme.TargetTags & (FashionStyleTag.Princess | FashionStyleTag.Tropical)) != 0 && rng.NextDouble() > 0.45;
        if (useDress)
        {
            var dress = PickBest(GarmentSlot.Dress);
            if (dress is not null)
            {
                look.DressId = dress.Id;
                look.TopId = null;
                look.BottomId = null;
                look.PrimaryOutfitHex = dress.DefaultPrimaryHex;
                look.SecondaryOutfitHex = dress.DefaultSecondaryHex;
                look.OutfitPattern = dress.DefaultPattern;
            }
        }
        else
        {
            var top = PickBest(GarmentSlot.Top);
            var bottom = PickBest(GarmentSlot.Bottom);
            look.DressId = null;
            look.TopId = top?.Id ?? look.TopId;
            look.BottomId = bottom?.Id ?? look.BottomId;
            if (top is not null)
            {
                look.PrimaryOutfitHex = theme.RecommendedPaletteHex.Length > 0 ? theme.RecommendedPaletteHex[0] : top.DefaultPrimaryHex;
                look.SecondaryOutfitHex = theme.RecommendedPaletteHex.Length > 1 ? theme.RecommendedPaletteHex[1] : top.DefaultSecondaryHex;
            }
            if (bottom is not null)
                look.OutfitPattern = bottom.DefaultPattern;
        }

        look.HairId = PickBest(GarmentSlot.Hair)?.Id ?? look.HairId;
        look.OuterwearId = PickBest(GarmentSlot.Outerwear)?.Id;
        look.ShoesId = PickBest(GarmentSlot.Shoes)?.Id ?? look.ShoesId;
        look.JewelryId = PickBest(GarmentSlot.Jewelry)?.Id;
        look.HeadwearId = PickBest(GarmentSlot.Headwear)?.Id;
        look.HandheldId = PickBest(GarmentSlot.Handheld)?.Id;
        look.AuraEffectId = PickBest(GarmentSlot.AuraEffect)?.Id;
        look.OutfitGlitter = true;

        makeup.SkinPrepped = true;
        makeup.EyeshadowHex = theme.RecommendedPaletteHex.Length > 1 ? theme.RecommendedPaletteHex[1] : 0xE6B96Bu;
        makeup.EyeshadowIntensity = 0.65f;
        makeup.BlushHex = 0xF38BA8u;
        makeup.BlushIntensity = 0.58f;
        makeup.LipstickHex = 0xDF6384u;
        makeup.LipstickIntensity = 0.80f;
        makeup.LipGloss = true;
        makeup.EyeGlitter = true;
    }

    public static (int Score, string LabelEn, string LabelId) EvaluateColorHarmony(
        uint primaryHex, uint secondaryHex, uint lipHex, uint eyeHex)
    {
        var (h1, s1, v1) = ToHsv(primaryHex);
        var (h2, s2, v2) = ToHsv(secondaryHex);
        var (h3, s3, _) = ToHsv(lipHex);
        var (h4, s4, _) = ToHsv(eyeHex);

        float diff12 = HueDiff(h1, h2);
        bool hasWarmGoldOrNeutral = s2 < 0.25f || (h2 is >= 28f and <= 56f && v2 > 0.65f);
        bool pastelBalanced = s1 <= 0.72f && s2 <= 0.75f && s3 <= 0.80f && s4 <= 0.80f;

        int score;
        string en, id;
        if (hasWarmGoldOrNeutral && pastelBalanced)
        {
            score = 94;
            en = "Royal Pastel & Nusantara Gold";
            id = "Pastel Elegan & Emas Nusantara";
        }
        else if (diff12 <= 38f)
        {
            score = 90;
            en = "Soft Analogous Harmony";
            id = "Harmoni Analog Lembut";
        }
        else if (MathF.Abs(diff12 - 180f) <= 32f)
        {
            score = 88;
            en = "Radiant Complementary Contrast";
            id = "Kontras Komplementer Cerah";
        }
        else if (MathF.Abs(diff12 - 120f) <= 28f)
        {
            score = 86;
            en = "Playful Triadic Bouquet";
            id = "Harmoni Triadik Ceria";
        }
        else
        {
            score = pastelBalanced ? 80 : 72;
            en = "Expressive Fusion Palette";
            id = "Palet Fusi Ekspresif";
        }

        if (HueDiff(h1, h3) <= 55f || s3 < 0.5f) score = Math.Min(100, score + 4);
        return (score, en, id);
    }

    internal static int EstimateThemeFit(EquippedLook look, ContestTheme theme)
    {
        var equipped = EnumerateEquippedItems(look);
        int matchedCount = 0;
        int totalChecked = 0;
        foreach (var item in equipped)
        {
            totalChecked++;
            if ((item.Tags & theme.TargetTags) != 0)
                matchedCount++;
        }

        if (totalChecked == 0) return 45;
        float ratio = (float)matchedCount / totalChecked;
        int score = (int)Math.Round(52 + ratio * 46);
        if (theme.BonusRegionId is not null && equipped.Any(i => string.Equals(i.NusantaraRegionId, theme.BonusRegionId, StringComparison.OrdinalIgnoreCase)))
            score = Math.Min(100, score + 8);
        return Math.Clamp(score, 40, 100);
    }

    internal static List<WardrobeItem> EnumerateEquippedItems(EquippedLook look)
    {
        var list = new List<WardrobeItem>(10);
        void Add(string? id)
        {
            var item = NusantaraCatalog.FindItem(id);
            if (item is not null) list.Add(item);
        }

        Add(look.HairId);
        if (!string.IsNullOrEmpty(look.DressId))
        {
            Add(look.DressId);
        }
        else
        {
            Add(look.TopId);
            Add(look.BottomId);
        }
        Add(look.OuterwearId);
        Add(look.ShoesId);
        Add(look.JewelryId);
        Add(look.HeadwearId);
        Add(look.HandheldId);
        Add(look.AuraEffectId);
        return list;
    }

    private static (float H, float S, float V) ToHsv(uint rgb)
    {
        float r = ((rgb >> 16) & 0xFF) / 255f;
        float g = ((rgb >> 8) & 0xFF) / 255f;
        float b = (rgb & 0xFF) / 255f;
        float max = MathF.Max(r, MathF.Max(g, b));
        float min = MathF.Min(r, MathF.Min(g, b));
        float d = max - min;

        float h = 0f;
        if (d > 1e-5f)
        {
            if (max == r) h = 60f * (((g - b) / d) % 6f);
            else if (max == g) h = 60f * (((b - r) / d) + 2f);
            else h = 60f * (((r - g) / d) + 4f);
            if (h < 0) h += 360f;
        }
        float s = max <= 1e-5f ? 0f : d / max;
        return (h, s, max);
    }

    private static float HueDiff(float a, float b)
    {
        float d = MathF.Abs(a - b) % 360f;
        return d > 180f ? 360f - d : d;
    }

    private static int PopCount(int v) => System.Numerics.BitOperations.PopCount((uint)v);
}
