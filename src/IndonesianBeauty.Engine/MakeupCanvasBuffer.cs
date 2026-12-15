using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;
using IndonesianBeauty.Core.Models;

namespace IndonesianBeauty.Engine;

/// <summary>
/// Live 256x256 interactive facial makeup painting buffer backed by Blitz.Net Texture2D.
/// Supports soft feathered brush strokes, mirror symmetry, glitter specks, face gems, eraser, and bounded undo.
/// </summary>
public sealed class MakeupCanvasBuffer
{
    public const int Size = 256;
    private const int MaxUndoSteps = 10;

    private readonly Texture2D _texture;
    private readonly List<uint[]> _undoStack = new(MaxUndoSteps);
    private readonly Random _rng = new(99173);

    public MakeupCanvasBuffer()
    {
        _texture = new Texture2D(Size, Size) { Name = "MakeupOverlay" };
    }

    public Texture2D Texture => _texture;
    public int StrokeCount { get; private set; }
    public bool CanUndo => _undoStack.Count > 0;

    public void BeginStrokeSnapshot()
    {
        if (_undoStack.Count >= MaxUndoSteps)
            _undoStack.RemoveAt(0);
        _undoStack.Add(_texture.Pixels.ToArray());
    }

    public bool Undo()
    {
        if (_undoStack.Count == 0) return false;
        var prev = _undoStack[^1];
        _undoStack.RemoveAt(_undoStack.Count - 1);
        Array.Copy(prev, _texture.Pixels, prev.Length);
        _texture.MarkDirty(new RectI(0, 0, Size, Size));
        StrokeCount = Math.Max(0, StrokeCount - 1);
        return true;
    }

    public void Clear()
    {
        BeginStrokeSnapshot();
        _texture.Clear(Color.Transparent);
        StrokeCount = 0;
    }

    public void PaintSegment(
        float x0, float y0, float x1, float y1,
        MakeupToolType tool, uint colorHex, float radius, float opacity, bool mirrorSymmetry)
    {
        float dx = x1 - x0;
        float dy = y1 - y0;
        float dist = MathF.Sqrt(dx * dx + dy * dy);
        float step = MathF.Max(1.5f, radius * 0.28f);
        int count = Math.Max(1, (int)MathF.Ceiling(dist / step));

        for (int i = 0; i <= count; i++)
        {
            float t = count == 0 ? 1f : (float)i / count;
            float px = x0 + dx * t;
            float py = y0 + dy * t;
            StampTool(px, py, tool, colorHex, radius, opacity);
            if (mirrorSymmetry)
                StampTool(Size - 1 - px, py, tool, colorHex, radius, opacity);
        }

        StrokeCount++;
        _texture.MarkDirty(new RectI(0, 0, Size, Size));
    }

    private void StampTool(float cx, float cy, MakeupToolType tool, uint colorHex, float radius, float opacity)
    {
        switch (tool)
        {
            case MakeupToolType.Eraser:
                EraseSoftCircle(cx, cy, radius * 1.15f, opacity);
                break;

            case MakeupToolType.FaceGemStamp:
                StampFaceGem(cx, cy, MathF.Max(4f, radius * 0.42f), colorHex);
                break;

            case MakeupToolType.GlitterScatter:
                for (int i = 0; i < 6; i++)
                {
                    float a = (float)(_rng.NextDouble() * Math.PI * 2.0);
                    float d = (float)_rng.NextDouble() * radius;
                    float gx = cx + MathF.Cos(a) * d;
                    float gy = cy + MathF.Sin(a) * d;
                    uint c = (i & 1) == 0 ? 0xFFFDF5u : colorHex;
                    DrawSoftCircle(gx, gy, 2.2f, c, Math.Clamp(opacity * 1.3f, 0.35f, 0.95f), 0.35f);
                }
                break;

            case MakeupToolType.EyelinerPen:
                DrawSoftCircle(cx, cy, MathF.Max(2.2f, radius * 0.32f), colorHex, Math.Clamp(opacity * 1.15f, 0.4f, 0.95f), 0.72f);
                break;

            case MakeupToolType.FaceWashBubble:
                DrawSoftCircle(cx, cy, radius * 0.9f, 0xFFF8FCu, opacity * 0.14f, 0.12f);
                break;

            case MakeupToolType.MoisturizerGlow:
            case MakeupToolType.HighlighterWand:
                DrawSoftCircle(cx, cy, radius * 1.1f, 0xFFF6DFu, opacity * 0.22f, 0.15f);
                break;

            default:
                DrawSoftCircle(cx, cy, radius, colorHex, opacity * 0.42f, 0.22f);
                break;
        }
    }

    private void StampFaceGem(float cx, float cy, float r, uint gemHex)
    {
        DrawSoftCircle(cx, cy, r * 1.25f, 0xE6B95Cu, 0.85f, 0.75f);
        DrawSoftCircle(cx, cy, r * 0.85f, gemHex, 0.95f, 0.80f);
        DrawSoftCircle(cx - r * 0.28f, cy - r * 0.28f, r * 0.32f, 0xFFFFFFu, 0.95f, 0.70f);
    }

    private void DrawSoftCircle(float cx, float cy, float radius, uint colorHex, float opacity, float hardness)
    {
        int xMin = Math.Max(0, (int)MathF.Floor(cx - radius - 1));
        int xMax = Math.Min(Size - 1, (int)MathF.Ceiling(cx + radius + 1));
        int yMin = Math.Max(0, (int)MathF.Floor(cy - radius - 1));
        int yMax = Math.Min(Size - 1, (int)MathF.Ceiling(cy + radius + 1));

        byte sr = (byte)((colorHex >> 16) & 0xFF);
        byte sg = (byte)((colorHex >> 8) & 0xFF);
        byte sb = (byte)(colorHex & 0xFF);
        float invR = 1f / MathF.Max(0.5f, radius);
        var pixels = _texture.Pixels;

        for (int y = yMin; y <= yMax; y++)
        {
            float dy = y - cy;
            int row = y * Size;
            for (int x = xMin; x <= xMax; x++)
            {
                float dx = x - cx;
                float d = MathF.Sqrt(dx * dx + dy * dy) * invR;
                if (d >= 1f) continue;

                float falloff = d <= hardness
                    ? 1f
                    : 1f - ((d - hardness) / MathF.Max(0.01f, 1f - hardness));
                falloff *= falloff;
                byte sa = (byte)Math.Clamp(falloff * opacity * 255f, 0, 255);
                if (sa == 0) continue;

                pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], sr, sg, sb, sa);
            }
        }
    }

    private void EraseSoftCircle(float cx, float cy, float radius, float strength)
    {
        int xMin = Math.Max(0, (int)MathF.Floor(cx - radius - 1));
        int xMax = Math.Min(Size - 1, (int)MathF.Ceiling(cx + radius + 1));
        int yMin = Math.Max(0, (int)MathF.Floor(cy - radius - 1));
        int yMax = Math.Min(Size - 1, (int)MathF.Ceiling(cy + radius + 1));
        float invR = 1f / MathF.Max(0.5f, radius);
        var pixels = _texture.Pixels;

        for (int y = yMin; y <= yMax; y++)
        {
            float dy = y - cy;
            int row = y * Size;
            for (int x = xMin; x <= xMax; x++)
            {
                float dx = x - cx;
                float d = MathF.Sqrt(dx * dx + dy * dy) * invR;
                if (d >= 1f) continue;

                float keep = 1f - (1f - d) * Math.Clamp(strength, 0.2f, 1f);
                uint c = pixels[row + x];
                byte r = (byte)((c & 0xFF) * keep);
                byte g = (byte)(((c >> 8) & 0xFF) * keep);
                byte b = (byte)(((c >> 16) & 0xFF) * keep);
                byte a = (byte)(((c >> 24) & 0xFF) * keep);
                pixels[row + x] = ColorUtil.PackRgba(r, g, b, a);
            }
        }
    }
}
