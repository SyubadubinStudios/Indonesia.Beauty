using System.Text.Json;
using IndonesianBeauty.Core.Data;
using IndonesianBeauty.Core.Models;

namespace IndonesianBeauty.Core.Services;

public sealed record ParentalGateChallenge(int Left, int Right, string PromptEn, string PromptId, int ExpectedAnswer);

public sealed class PlayerSaveService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _savePath;

    public PlayerSaveService(string? customPath = null)
    {
        if (!string.IsNullOrWhiteSpace(customPath))
        {
            _savePath = customPath;
        }
        else
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dir = Path.Combine(appData, "SyubadubinStudios", "IndonesianBeauty");
            _savePath = Path.Combine(dir, "player-profile.json");
        }
    }

    public string SavePath => _savePath;

    public PlayerProfile LoadOrCreateDefault()
    {
        try
        {
            if (File.Exists(_savePath))
            {
                string json = File.ReadAllText(_savePath);
                var loaded = JsonSerializer.Deserialize<PlayerProfile>(json, JsonOptions);
                if (loaded is not null)
                {
                    EnsureDefaults(loaded);
                    return loaded;
                }
            }
        }
        catch
        {
            // Fall back cleanly to a fresh profile if a corrupted save is encountered.
        }

        var profile = CreateDefaultProfile();
        EnsureDefaults(profile);
        return profile;
    }

    public void Save(PlayerProfile profile)
    {
        string? dir = Path.GetDirectoryName(_savePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        string tempPath = _savePath + ".tmp";
        string json = JsonSerializer.Serialize(profile, JsonOptions);
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, _savePath, overwrite: true);
    }

    public static PlayerProfile CreateDefaultProfile()
    {
        var profile = new PlayerProfile
        {
            StylistName = "Ariana",
            Level = 3,
            Xp = 65,
            BeautyCoins = 1450,
            FashionGems = 40,
            PreferredLanguage = "id"
        };
        EnsureDefaults(profile);
        return profile;
    }

    private static void EnsureDefaults(PlayerProfile profile)
    {
        foreach (var item in NusantaraCatalog.Wardrobe)
            if (item.StartsUnlocked)
                profile.UnlockedItemIds.Add(item.Id);

        foreach (var fac in NusantaraCatalog.Facilities)
            profile.FacilityLevels.TryAdd(fac.Id, fac.Id is "beauty-salon" or "fashion-boutique" ? 1 : 0);

        profile.ActiveCharacter ??= new CharacterProfile();
        profile.ActiveLook ??= new EquippedLook();
        profile.ActiveMakeup ??= new MakeupState();
    }

    public static ParentalGateChallenge CreateParentalGate(Random? rng = null)
    {
        rng ??= Random.Shared;
        int a = rng.Next(6, 14);
        int b = rng.Next(4, 12);
        return new ParentalGateChallenge(
            a, b,
            $"Parent Check: What is {a} × {b}?",
            $"Verifikasi Orang Tua: Berapakah {a} × {b}?",
            a * b);
    }

    public static bool VerifyParentalGate(ParentalGateChallenge challenge, string? input)
        => int.TryParse(input?.Trim(), out int val) && val == challenge.ExpectedAnswer;
}
