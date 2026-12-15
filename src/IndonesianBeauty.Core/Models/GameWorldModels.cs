namespace IndonesianBeauty.Core.Models;

public sealed record NusantaraRegion(
    string Id,
    string Name,
    string IslandGroupEn,
    string IslandGroupId,
    double MapX,
    double MapY,
    string SignatureOutfitEn,
    string SignatureOutfitId,
    string CulturalFactEn,
    string CulturalFactId,
    string TriviaQuestionEn,
    string TriviaQuestionId,
    string[] TriviaOptionsEn,
    string[] TriviaOptionsId,
    int CorrectOptionIndex,
    string RewardItemId,
    string BackdropId,
    int RewardCoins,
    uint AccentHex);

public sealed record StoryChapter(
    int Number,
    string Id,
    string TitleEn,
    string TitleId,
    string Location,
    string MentorName,
    string MentorSpriteId,
    string DialogueEn,
    string DialogueId,
    string ObjectiveEn,
    string ObjectiveId,
    FashionStyleTag RequiredTags,
    string? PreferredRegionId,
    int TargetScore,
    int RewardCoins,
    int RewardGems,
    string? UnlockItemId);

public sealed record ContestTheme(
    string Id,
    string TitleEn,
    string TitleId,
    string CategoryEn,
    string CategoryId,
    string BriefEn,
    string BriefId,
    FashionStyleTag TargetTags,
    uint[] RecommendedPaletteHex,
    string? BonusRegionId,
    string BackdropId,
    int RewardCoins,
    int RewardGems,
    int MinScoreForCrown);

public sealed record ContestScoreBreakdown(
    int ThemeFitScore,        // 0..100 (weight 30%)
    int ColorHarmonyScore,    // 0..100 (weight 20%)
    int CreativityScore,      // 0..100 (weight 20%)
    int MakeupHairScore,      // 0..100 (weight 15%)
    int AccessoriesScore,     // 0..100 (weight 10%)
    int CulturalBonusScore,   // 0..100 (weight 5%)
    int TotalScore,           // weighted 0..100
    int Stars,                // 1..5
    int CoinsEarned,
    int GemsEarned,
    int XpEarned,
    string HarmonyLabelEn,
    string HarmonyLabelId,
    string JudgePraiseEn,
    string JudgePraiseId);

public sealed record BoutiqueFacility(
    string Id,
    string NameEn,
    string NameId,
    string DescriptionEn,
    string DescriptionId,
    int BaseUpgradeCost,
    int CoinsBonusPerClient,
    int MaxLevel);

public sealed record BoutiqueClientBrief(
    string Id,
    string ClientName,
    string ClientOrigin,
    string RequestEn,
    string RequestId,
    FashionStyleTag DesiredTags,
    uint PreferredAccentHex,
    string? PreferredRegionId,
    int RewardCoins,
    int RewardXp);

public sealed record StudioBackdrop(
    string Id,
    string NameEn,
    string NameId,
    string Region,
    string AssetFileName,
    uint AmbientTintHex);

public sealed class PlayerProfile
{
    public string StylistName { get; set; } = "Ariana";
    public int Level { get; set; } = 1;
    public int Xp { get; set; }
    public int BeautyCoins { get; set; } = 1200;
    public int FashionGems { get; set; } = 35;
    public string PreferredLanguage { get; set; } = "id";
    public bool MusicEnabled { get; set; } = true;
    public bool SfxEnabled { get; set; } = true;
    public int DailyPlayLimitMinutes { get; set; } = 60;
    public int ContestsWon { get; set; }
    public int ClientsServed { get; set; }
    public int MagazineCoversSaved { get; set; }
    public int BatikDesignsCreated { get; set; }

    public HashSet<string> UnlockedItemIds { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> CompletedRegionIds { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<int> CompletedStoryChapters { get; set; } = new();
    public Dictionary<string, int> FacilityLevels { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public CharacterProfile ActiveCharacter { get; set; } = new();
    public EquippedLook ActiveLook { get; set; } = new();
    public MakeupState ActiveMakeup { get; set; } = new();

    public static string GetRankTitle(int level, bool indonesian) => level switch
    {
        <= 5 => indonesian ? "Pemula Fashion" : "Fashion Beginner",
        <= 10 => indonesian ? "Junior Stylist" : "Junior Stylist",
        <= 20 => indonesian ? "Makeup Artist" : "Makeup Artist",
        <= 30 => indonesian ? "Desainer Busana" : "Fashion Designer",
        <= 40 => indonesian ? "Pemilik Butik" : "Boutique Owner",
        <= 50 => indonesian ? "Selebriti Fashion" : "Fashion Celebrity",
        <= 70 => indonesian ? "Superstar Fashion" : "Fashion Superstar",
        <= 90 => indonesian ? "Legenda Fashion" : "Fashion Legend",
        _ => indonesian ? "Ikon Fashion Indonesia" : "Indonesian Fashion Icon"
    };

    public int XpForNextLevel => 100 + (Level - 1) * 45;

    public bool AddXp(int amount)
    {
        if (amount <= 0 || Level >= 100) return false;
        bool leveledUp = false;
        Xp += amount;
        while (Level < 100 && Xp >= XpForNextLevel)
        {
            Xp -= XpForNextLevel;
            Level++;
            leveledUp = true;
        }
        return leveledUp;
    }
}
