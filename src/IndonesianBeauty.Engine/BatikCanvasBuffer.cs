using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;
using IndonesianBeauty.Core.Models;

namespace IndonesianBeauty.Engine;

/// <summary>
/// Interactive 256x256 Nusantara Batik &amp; Tenun Canting Canvas.
/// Designs drawn here can be worn directly on the fashion doll's Kebaya, Batik Skirt, or Gown!
/// </summary>
public sealed class BatikCanvasBuffer
{
    public const int Size = 256;
    private readonly Texture2D _texture;
    private uint _baseDyeHex = 0xF7E4C8u;

    public BatikCanvasBuffer()
    {
        _texture = new Texture2D(Size, Size) { Name = "CustomBatikFabric" };
        StampClassicKawung(_baseDyeHex, 0xB87E3Cu, 0xE6A0B8u);
    }

    public Texture2D Texture => _texture;
    public uint BaseDyeHex => _baseDyeHex;
    public bool HasUserArtwork { get; private set; }
    public int Version => _texture.Version;

    public void FillBaseDye(uint baseHex)
    {
        _baseDyeHex = baseHex;
        var pixels = _texture.Pixels;
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                // Subtle woven cotton texture grain
                int weave = ((x ^ y) & 3) == 0 ? 5 : 0;
                byte r = (byte)Math.Clamp(((baseHex >> 16) & 0xFF) - weave, 0, 255);
                byte g = (byte)Math.Clamp(((baseHex >> 8) & 0xFF) - weave, 0, 255);
                byte b = (byte)Math.Clamp((baseHex & 0xFF) - weave, 0, 255);
                pixels[y * Size + x] = ColorUtil.PackRgba(r, g, b, 255);
            }
        }
        _texture.MarkDirty(new RectI(0, 0, Size, Size));
    }

    public void PaintCantingStroke(float x0, float y0, float x1, float y1, uint colorHex, float radius, BatikSymmetryMode symmetry)
    {
        float dx = x1 - x0;
        float dy = y1 - y0;
        float dist = MathF.Sqrt(dx * dx + dy * dy);
        int steps = Math.Max(1, (int)MathF.Ceiling(dist / MathF.Max(1.5f, radius * 0.35f)));

        for (int i = 0; i <= steps; i++)
        {
            float t = steps == 0 ? 1f : (float)i / steps;
            float px = x0 + dx * t;
            float py = y0 + dy * t;
            StampWithSymmetry(px, py, colorHex, radius, symmetry);
        }

        HasUserArtwork = true;
        _texture.MarkDirty(new RectI(0, 0, Size, Size));
    }

    public void StampClassicKawung(uint baseHex, uint sogaGoldHex, uint sakuraAccentHex)
    {
        FillBaseDye(baseHex);
        int cell = 64;
        for (int cy = 0; cy < Size; cy += cell)
        {
            for (int cx = 0; cx < Size; cx += cell)
            {
                float mx = cx + cell * 0.5f;
                float my = cy + cell * 0.5f;
                DrawEllipseRing(mx - 14, my - 14, 11, 15, sogaGoldHex);
                DrawEllipseRing(mx + 14, my - 14, 11, 15, sogaGoldHex);
                DrawEllipseRing(mx - 14, my + 14, 11, 15, sogaGoldHex);
                DrawEllipseRing(mx + 14, my + 14, 11, 15, sogaGoldHex);
                DrawDot(mx, my, 7.5f, sakuraAccentHex);
                DrawDot(mx, my, 3.2f, 0xFFFBF0u);
            }
        }
        HasUserArtwork = true;
        _texture.MarkDirty(new RectI(0, 0, Size, Size));
    }

    public void StampParangWaves(uint baseHex, uint sogaHex, uint goldHex)
    {
        FillBaseDye(baseHex);
        var pixels = _texture.Pixels;
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float diag = (x + y) * 0.14f;
                float wave = MathF.Sin(diag) + 0.35f * MathF.Sin((x - y) * 0.24f);
                if (MathF.Abs(wave) < 0.28f)
                    pixels[y * Size + x] = ColorUtil.PackRgbOpaque(sogaHex);
                else if (MathF.Abs(wave - 0.65f) < 0.15f)
                    pixels[y * Size + x] = ColorUtil.PackRgbOpaque(goldHex);
            }
        }
        HasUserArtwork = true;
        _texture.MarkDirty(new RectI(0, 0, Size, Size));
    }

    public void StampMegaMendung(uint baseHex, uint cloudBlueHex, uint creamHighlightHex)
    {
        FillBaseDye(baseHex);
        for (int row = 24; row < Size; row += 64)
        {
            int offset = ((row / 64) & 1) * 44;
            for (int col = -20; col < Size + 40; col += 88)
            {
                float cx = col + offset;
                DrawDot(cx, row, 22f, cloudBlueHex);
                DrawDot(cx - 18, row + 6, 15f, cloudBlueHex);
                DrawDot(cx + 18, row + 6, 15f, cloudBlueHex);
                DrawDot(cx, row + 2, 14f, ColorUtil.Lighten(cloudBlueHex, 0.32f));
                DrawDot(cx, row + 4, 7f, creamHighlightHex);
            }
        }
        HasUserArtwork = true;
        _texture.MarkDirty(new RectI(0, 0, Size, Size));
    }

    public void StampSongketGold(uint baseHex, uint goldHex, uint roseHex)
    {
        FillBaseDye(baseHex);
        var pixels = _texture.Pixels;
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                int gx = Math.Abs((x % 32) - 16);
                int gy = Math.Abs((y % 32) - 16);
                int manhattan = gx + gy;
                if (manhattan is 12 or 13)
                    pixels[y * Size + x] = ColorUtil.PackRgbOpaque(goldHex);
                else if (manhattan <= 4)
                    pixels[y * Size + x] = ColorUtil.PackRgbOpaque(roseHex);
                else if (y % 32 is 0 or 1)
                    pixels[y * Size + x] = ColorUtil.PackRgbOpaque(ColorUtil.Lighten(goldHex, 0.2f));
            }
        }
        HasUserArtwork = true;
        _texture.MarkDirty(new RectI(0, 0, Size, Size));
    }

    private void StampWithSymmetry(float x, float y, uint colorHex, float radius, BatikSymmetryMode mode)
    {
        float wx = ((x % Size) + Size) % Size;
        float wy = ((y % Size) + Size) % Size;

        switch (mode)
        {
            case BatikSymmetryMode.Freehand:
                DrawDot(wx, wy, radius, colorHex);
                break;

            case BatikSymmetryMode.MirrorHorizontal:
                DrawDot(wx, wy, radius, colorHex);
                DrawDot(Size - 1 - wx, wy, radius, colorHex);
                break;

            case BatikSymmetryMode.KawungFourWay:
                for (int ty = 0; ty < 2; ty++)
                for (int tx = 0; tx < 2; tx++)
                {
                    float lx = (wx % 128f);
                    float ly = (wy % 128f);
                    float ox = tx * 128f;
                    float oy = ty * 128f;
                    DrawDot(ox + lx, oy + ly, radius, colorHex);
                    DrawDot(ox + (127f - lx), oy + ly, radius, colorHex);
                    DrawDot(ox + lx, oy + (127f - ly), radius, colorHex);
                    DrawDot(ox + (127f - lx), oy + (127f - ly), radius, colorHex);
                }
                break;

            case BatikSymmetryMode.DiagonalParang:
                for (int k = -2; k <= 2; k++)
                {
                    float dx = ((wx + k * 64f) % Size + Size) % Size;
                    float dy = ((wy + k * 64f) % Size + Size) % Size;
                    DrawDot(dx, dy, radius, colorHex);
                }
                break;

            case BatikSymmetryMode.SongketTile:
                float sx = wx % 64f;
                float sy = wy % 64f;
                for (int oy = 0; oy < Size; oy += 64)
                for (int ox = 0; ox < Size; ox += 64)
                {
                    DrawDot(ox + sx, oy + sy, radius, colorHex);
                    DrawDot(ox + (63f - sx), oy + sy, radius, colorHex);
                }
                break;
        }
    }

    private void DrawEllipseRing(float cx, float cy, float rx, float ry, uint hex)
    {
        uint col = ColorUtil.PackRgbOpaque(hex);
        uint inner = ColorUtil.PackRgbOpaque(ColorUtil.Lighten(hex, 0.35f));
        var pixels = _texture.Pixels;
        int x0 = Math.Max(0, (int)(cx - rx - 2)), x1 = Math.Min(Size - 1, (int)(cx + rx + 2));
        int y0 = Math.Max(0, (int)(cy - ry - 2)), y1 = Math.Min(Size - 1, (int)(cy + ry + 2));
        for (int y = y0; y <= y1; y++)
        for (int x = x0; x <= x1; x++)
        {
            float nx = (x - cx) / rx;
            float ny = (y - cy) / ry;
            float d = nx * nx + ny * ny;
            if (d <= 1.0f && d >= 0.45f)
                pixels[y * Size + x] = col;
            else if (d < 0.25f)
                pixels[y * Size + x] = inner;
        }
    }

    private void DrawDot(float cx, float cy, float radius, uint hex)
    {
        int xMin = Math.Max(0, (int)MathF.Floor(cx - radius));
        int xMax = Math.Min(Size - 1, (int)MathF.Ceiling(cx + radius));
        int yMin = Math.Max(0, (int)MathF.Floor(cy - radius));
        int yMax = Math.Min(Size - 1, (int)MathF.Ceiling(cy + radius));
        float r2 = radius * radius;
        uint col = ColorUtil.PackRgbOpaque(hex);
        var pixels = _texture.Pixels;

        for (int y = yMin; y <= yMax; y++)
        {
            float dy = y - cy;
            int row = y * Size;
            for (int x = xMin; x <= xMax; x++)
            {
                float dx = x - cx;
                if (dx * dx + dy * dy <= r2)
                    pixels[row + x] = col;
            }
        }
    }
}
