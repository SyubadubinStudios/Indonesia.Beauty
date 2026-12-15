using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;

namespace IndonesianBeauty.Engine;

public enum NailPatternKind
{
    SolidGloss,
    PastelOmbre,
    FrenchGoldTip,
    BatikDots,
    MelatiBlossom
}

public sealed class NailDesign
{
    public uint BaseHex { get; set; } = 0xF7B8CCu;
    public uint AccentHex { get; set; } = 0xE6B95Cu;
    public NailPatternKind Pattern { get; set; } = NailPatternKind.PastelOmbre;
    public bool HasGlitter { get; set; } = true;
    public bool HasGem { get; set; } = true;
}

/// <summary>
/// Interactive 5-nail Nail Art Salon renderer in Blitz.Net.
/// </summary>
public sealed class NailArtCanvasBuffer
{
    public NailDesign[] Nails { get; } =
    [
        new() { BaseHex = 0xF7B8CCu, AccentHex = 0xE6B95Cu, Pattern = NailPatternKind.MelatiBlossom },
        new() { BaseHex = 0xE7D4F5u, AccentHex = 0xFFFDF8u, Pattern = NailPatternKind.PastelOmbre },
        new() { BaseHex = 0xF9C6B4u, AccentHex = 0xE6B95Cu, Pattern = NailPatternKind.FrenchGoldTip },
        new() { BaseHex = 0xF7B8CCu, AccentHex = 0xE05A86u, Pattern = NailPatternKind.BatikDots },
        new() { BaseHex = 0xC6DECBu, AccentHex = 0xE6B95Cu, Pattern = NailPatternKind.SolidGloss }
    ];

    public int SelectedNailIndex { get; set; }

    public int HitTestNail(float x, float y, float width, float height)
    {
        float cx = width * 0.5f;
        float baseY = height * 0.62f;
        (float ox, float oy, float rx, float ry)[] layout = GetNailLayout(cx, baseY);
        for (int i = 0; i < 5; i++)
        {
            float dx = (x - layout[i].ox) / (layout[i].rx * 1.25f);
            float dy = (y - layout[i].oy) / (layout[i].ry * 1.25f);
            if (dx * dx + dy * dy <= 1f) return i;
        }
        return -1;
    }

    public void Draw(SpriteBatch batch, float width, float height, uint skinHex, uint skinShadowHex, float time)
    {
        float cx = width * 0.5f;
        float baseY = height * 0.62f;

        // Soft velvet cushion backdrop
        batch.FillCircle(new System.Numerics.Vector2(cx, baseY + 125), 255f, ColorUtil.FromRgb(0xFBE9F0u, 225));
        batch.DrawCircle(new System.Numerics.Vector2(cx, baseY + 125), 250f, ColorUtil.FromRgb(0xE6B95Cu, 130), 2.5f);

        // Sculpted connected palm & hand base spanning smoothly under all 5 fingers
        var skin = ColorUtil.FromRgb(skinHex);
        var shadow = ColorUtil.FromRgb(skinShadowHex);
        batch.FillCircle(new System.Numerics.Vector2(cx, baseY + 165), 165f, shadow);
        batch.FillCircle(new System.Numerics.Vector2(cx, baseY + 162), 159f, skin);
        batch.FillRect(new Rect(cx - 166f, baseY + 100f, 332f, 190f), skin);

        var layout = GetNailLayout(cx, baseY);
        for (int i = 0; i < 5; i++)
        {
            var (nx, ny, rx, ry) = layout[i];
            // Finger body
            batch.FillRect(new Rect(nx - rx * 1.18f, ny + 8, rx * 2.36f, 175f), shadow);
            batch.FillRect(new Rect(nx - rx * 1.06f, ny + 8, rx * 2.12f, 175f), skin);
            batch.FillCircle(new System.Numerics.Vector2(nx, ny + 10), rx * 1.12f, skin);

            // Selection halo
            if (i == SelectedNailIndex)
            {
                float pulse = 2f + MathF.Sin(time * 5f) * 2.5f;
                batch.DrawCircle(new System.Numerics.Vector2(nx, ny - 4), ry + 9f + pulse, ColorUtil.FromRgb(0xE05A86u, 210), 2.5f);
            }

            DrawSingleNail(batch, Nails[i], nx, ny - 4, rx, ry, time);
        }
    }

    private static void DrawSingleNail(SpriteBatch batch, NailDesign d, float cx, float cy, float rx, float ry, float time)
    {
        var baseCol = ColorUtil.FromRgb(d.BaseHex);
        var darkCol = ColorUtil.FromRgb(ColorUtil.Darken(d.BaseHex, 0.14f));
        var accentCol = ColorUtil.FromRgb(d.AccentHex);

        // Rounded almond nail shape via stacked ellipses
        batch.FillCircle(new System.Numerics.Vector2(cx, cy + ry * 0.25f), rx + 1.5f, darkCol);
        batch.FillRect(new Rect(cx - rx - 1.5f, cy - ry * 0.35f, (rx + 1.5f) * 2f, ry * 0.65f), darkCol);
        batch.FillCircle(new System.Numerics.Vector2(cx, cy - ry * 0.35f), rx + 1.5f, darkCol);

        batch.FillCircle(new System.Numerics.Vector2(cx, cy + ry * 0.22f), rx, baseCol);
        batch.FillRect(new Rect(cx - rx, cy - ry * 0.35f, rx * 2f, ry * 0.6f), baseCol);
        batch.FillCircle(new System.Numerics.Vector2(cx, cy - ry * 0.35f), rx, baseCol);

        switch (d.Pattern)
        {
            case NailPatternKind.PastelOmbre:
                batch.FillCircle(new System.Numerics.Vector2(cx, cy - ry * 0.38f), rx * 0.92f, ColorUtil.FromRgb(d.AccentHex, 155));
                batch.FillCircle(new System.Numerics.Vector2(cx, cy - ry * 0.15f), rx * 0.88f, ColorUtil.FromRgb(d.AccentHex, 85));
                break;

            case NailPatternKind.FrenchGoldTip:
                batch.FillCircle(new System.Numerics.Vector2(cx, cy - ry * 0.42f), rx * 0.94f, accentCol);
                batch.FillCircle(new System.Numerics.Vector2(cx, cy - ry * 0.22f), rx * 0.88f, baseCol);
                break;

            case NailPatternKind.BatikDots:
                for (int r = -1; r <= 1; r++)
                for (int c = -1; c <= 1; c++)
                    batch.FillCircle(new System.Numerics.Vector2(cx + c * rx * 0.48f, cy + r * ry * 0.28f), 2.8f, accentCol);
                break;

            case NailPatternKind.MelatiBlossom:
                float fx = cx, fy = cy;
                for (int p = 0; p < 5; p++)
                {
                    float a = p * MathF.PI * 2f / 5f;
                    batch.FillCircle(new System.Numerics.Vector2(fx + MathF.Cos(a) * 6.5f, fy + MathF.Sin(a) * 6.5f), 4.2f, ColorUtil.FromRgb(0xFFFDF8u));
                }
                batch.FillCircle(new System.Numerics.Vector2(fx, fy), 3.4f, accentCol);
                break;
        }

        // Specular glossy streak
        batch.FillRect(new Rect(cx - rx * 0.58f, cy - ry * 0.52f, rx * 0.28f, ry * 0.78f), ColorUtil.FromRgb(0xFFFFFFu, 115));

        if (d.HasGlitter)
        {
            float twinkle = 0.55f + 0.45f * MathF.Sin(time * 5.2f + cx * 0.1f);
            byte ga = (byte)(twinkle * 235);
            batch.FillCircle(new System.Numerics.Vector2(cx + rx * 0.35f, cy - ry * 0.2f), 2.3f, ColorUtil.FromRgb(0xFFFDF2u, ga));
            batch.FillCircle(new System.Numerics.Vector2(cx - rx * 0.25f, cy + ry * 0.15f), 2.0f, ColorUtil.FromRgb(0xFFE49Eu, ga));
        }

        if (d.HasGem)
        {
            var gemPos = new System.Numerics.Vector2(cx, cy + ry * 0.32f);
            batch.FillCircle(gemPos, 5.2f, ColorUtil.FromRgb(0xE6B95Cu));
            batch.FillCircle(gemPos, 3.6f, ColorUtil.FromRgb(0xFFF4FAu));
            batch.FillCircle(gemPos - new System.Numerics.Vector2(1.2f, 1.2f), 1.4f, ColorUtil.FromRgb(0xFFFFFFu));
        }
    }

    private static (float Ox, float Oy, float Rx, float Ry)[] GetNailLayout(float cx, float baseY) =>
    [
        (cx - 148f, baseY + 34f, 22f, 34f),
        (cx - 76f,  baseY - 22f, 23f, 38f),
        (cx,        baseY - 46f, 24f, 40f),
        (cx + 76f,  baseY - 18f, 22f, 37f),
        (cx + 144f, baseY + 28f, 19f, 31f)
    ];
}
