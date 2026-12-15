namespace IndonesianBeauty.Core.Models;

public enum VisualStyleMode
{
    CuteDoll,
    FashionPrincess,
    AnimeFashion
}

public enum FaceShape
{
    Oval,
    Round,
    Heart,
    Square,
    Long
}

public enum EyeShape
{
    Round,
    Almond,
    Monolid,
    CatEyes,
    AnimeSparkle
}

public enum EyebrowShape
{
    SoftArch,
    Straight,
    Feathered,
    RoyalCurve
}

public enum NoseShape
{
    Button,
    SoftBridge,
    Classic,
    Delicate
}

public enum LipShape
{
    Rosebud,
    FullSmile,
    HeartBow,
    SoftNatural
}

public enum ExpressionType
{
    JoyfulSmile,
    GentleBeam,
    PlayfulWink,
    ConfidentRunway,
    StarryWonder,
    ShyBlush
}

public enum PoseType
{
    GracefulIdle,
    RunwayHandOnHip,
    NusantaraGreeting,
    TwirlSparkle,
    EditorialPortrait
}

public sealed record SkinTonePreset(
    string Id,
    string NameEn,
    string NameId,
    uint BaseHex,
    uint ShadowHex,
    uint HighlightHex);

public sealed record CharacterPreset(
    string Id,
    string Name,
    string RegionEn,
    string RegionId,
    string StyleSummaryEn,
    string StyleSummaryId,
    string SkinToneId,
    FaceShape FaceShape,
    EyeShape EyeShape,
    uint EyeColorHex,
    string DefaultHairId,
    uint DefaultHairColorHex,
    string DefaultTopId,
    string DefaultBottomId,
    string DefaultHeadwearId,
    string? ShowcaseSpriteId = null);

public sealed class CharacterProfile
{
    public string PresetId { get; set; } = "ayu";
    public string DisplayName { get; set; } = "Ayu";
    public string RegionName { get; set; } = "Jawa";
    public VisualStyleMode StyleMode { get; set; } = VisualStyleMode.AnimeFashion;
    public string SkinToneId { get; set; } = "warm-sawo";
    public FaceShape FaceShape { get; set; } = FaceShape.Oval;
    public EyeShape EyeShape { get; set; } = EyeShape.AnimeSparkle;
    public EyebrowShape EyebrowShape { get; set; } = EyebrowShape.SoftArch;
    public NoseShape NoseShape { get; set; } = NoseShape.Delicate;
    public LipShape LipShape { get; set; } = LipShape.Rosebud;
    public uint EyeColorHex { get; set; } = 0x5A321Eu;
    public ExpressionType Expression { get; set; } = ExpressionType.JoyfulSmile;
    public PoseType Pose { get; set; } = PoseType.GracefulIdle;
    public bool HasFreckles { get; set; }
    public bool HasDimples { get; set; } = true;
    public bool HasBeautyMark { get; set; }
    public float HeadProportion { get; set; } = 1.0f;

    public CharacterProfile Clone() => (CharacterProfile)MemberwiseClone();
}
