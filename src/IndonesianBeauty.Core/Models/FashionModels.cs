namespace IndonesianBeauty.Core.Models;

public enum GarmentSlot
{
    Hair,
    Top,
    Bottom,
    Dress,
    Outerwear,
    Shoes,
    Jewelry,
    Headwear,
    Handheld,
    AuraEffect
}

[Flags]
public enum FashionStyleTag
{
    None = 0,
    Casual = 1 << 0,
    Cute = 1 << 1,
    Formal = 1 << 2,
    Party = 1 << 3,
    Princess = 1 << 4,
    Traditional = 1 << 5,
    ModernEthnic = 1 << 6,
    Hijab = 1 << 7,
    Streetwear = 1 << 8,
    Kawaii = 1 << 9,
    Festival = 1 << 10,
    Tropical = 1 << 11,
    Royal = 1 << 12,
    Wedding = 1 << 13,
    School = 1 << 14
}

public enum FabricPatternType
{
    Solid,
    BatikParang,
    BatikKawung,
    BatikMegaMendung,
    SongketGold,
    UlosBatak,
    TenunIkat,
    DayakBeads,
    Sasirangan,
    PapuaMotif,
    LaceBrocade,
    GlitterTulle,
    CustomBatik
}

public sealed record WardrobeItem(
    string Id,
    string NameEn,
    string NameId,
    GarmentSlot Slot,
    string SilhouetteKey,
    FashionStyleTag Tags,
    uint DefaultPrimaryHex,
    uint DefaultSecondaryHex,
    FabricPatternType DefaultPattern,
    string? NusantaraRegionId,
    int CostCoins,
    bool StartsUnlocked,
    int RarityStars,
    bool SupportsRecolor = true,
    bool SupportsGlitter = true);

public enum MakeupStep
{
    SkinPrep,
    Foundation,
    Eyes,
    Face,
    Lips,
    Finishing
}

public enum MakeupToolType
{
    FaceWashBubble,
    MoisturizerGlow,
    FoundationBrush,
    EyeshadowBrush,
    EyelinerPen,
    BlushPuff,
    HighlighterWand,
    LipstickBrush,
    GlitterScatter,
    FaceGemStamp,
    Eraser
}

public sealed class MakeupState
{
    public bool SkinPrepped { get; set; } = true;
    public float FoundationGlow { get; set; } = 0.25f;
    public uint EyeshadowHex { get; set; } = 0xE6B96Bu;
    public float EyeshadowIntensity { get; set; } = 0.45f;
    public uint EyelinerHex { get; set; } = 0x3B232Eu;
    public float EyelinerIntensity { get; set; } = 0.70f;
    public uint BlushHex { get; set; } = 0xF38BA8u;
    public float BlushIntensity { get; set; } = 0.55f;
    public uint LipstickHex { get; set; } = 0xDF6384u;
    public float LipstickIntensity { get; set; } = 0.75f;
    public bool LipGloss { get; set; } = true;
    public bool EyeGlitter { get; set; } = true;
    public bool FaceGems { get; set; }
    public int CustomBrushStrokeCount { get; set; }

    public MakeupState Clone() => (MakeupState)MemberwiseClone();
}

public sealed class EquippedLook
{
    public string HairId { get; set; } = "hair-sanggul-melati";
    public uint HairPrimaryHex { get; set; } = 0x2F1E1Au;
    public uint HairHighlightHex { get; set; } = 0x6B473Au;
    public bool HairOmbre { get; set; }
    public bool HairGlitter { get; set; }

    public string? TopId { get; set; } = "top-kebaya-sakura";
    public string? BottomId { get; set; } = "bottom-batik-parang";
    public string? DressId { get; set; }
    public string? OuterwearId { get; set; } = "outer-selendang-silk";
    public string? ShoesId { get; set; } = "shoes-selop-gold";
    public string? JewelryId { get; set; } = "jewel-pearl-bros";
    public string? HeadwearId { get; set; } = "head-melati-crown";
    public string? HandheldId { get; set; } = "hand-batik-fan";
    public string? AuraEffectId { get; set; } = "aura-melati-petals";

    public uint PrimaryOutfitHex { get; set; } = 0xF5A8C0u;
    public uint SecondaryOutfitHex { get; set; } = 0xD7A455u;
    public FabricPatternType OutfitPattern { get; set; } = FabricPatternType.BatikParang;
    public bool OutfitGlitter { get; set; } = true;
    public float FabricOpacity { get; set; } = 1.0f;

    public bool UseCustomBatikOnGarment { get; set; }

    public EquippedLook Clone() => (EquippedLook)MemberwiseClone();
}

public enum BatikSymmetryMode
{
    Freehand,
    MirrorHorizontal,
    KawungFourWay,
    DiagonalParang,
    SongketTile
}
