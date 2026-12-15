using System.Runtime.CompilerServices;
using Blitz.Net.Mathematics;

namespace IndonesianBeauty.Engine;

public static class ColorUtil
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color FromRgb(uint hex, byte alpha = 255)
    {
        byte r = (byte)((hex >> 16) & 0xFF);
        byte g = (byte)((hex >> 8) & 0xFF);
        byte b = (byte)(hex & 0xFF);
        return new Color(r, g, b, alpha);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint PackRgba(byte r, byte g, byte b, byte a = 255)
        => (uint)(r | (g << 8) | (b << 16) | (a << 24));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint PackRgbOpaque(uint hex)
    {
        byte r = (byte)((hex >> 16) & 0xFF);
        byte g = (byte)((hex >> 8) & 0xFF);
        byte b = (byte)(hex & 0xFF);
        return PackRgba(r, g, b, 255);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color LerpRgb(uint a, uint b, float t, byte alpha = 255)
    {
        t = Math.Clamp(t, 0f, 1f);
        byte ar = (byte)((a >> 16) & 0xFF), ag = (byte)((a >> 8) & 0xFF), ab = (byte)(a & 0xFF);
        byte br = (byte)((b >> 16) & 0xFF), bg = (byte)((b >> 8) & 0xFF), bb = (byte)(b & 0xFF);
        return new Color(
            (byte)(ar + (br - ar) * t),
            (byte)(ag + (bg - ag) * t),
            (byte)(ab + (bb - ab) * t),
            alpha);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint Darken(uint hex, float amount)
    {
        float k = Math.Clamp(1f - amount, 0f, 1f);
        byte r = (byte)(((hex >> 16) & 0xFF) * k);
        byte g = (byte)(((hex >> 8) & 0xFF) * k);
        byte b = (byte)((hex & 0xFF) * k);
        return ((uint)r << 16) | ((uint)g << 8) | b;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint Lighten(uint hex, float amount)
    {
        float k = Math.Clamp(amount, 0f, 1f);
        byte r = (byte)(((hex >> 16) & 0xFF) + (255 - ((hex >> 16) & 0xFF)) * k);
        byte g = (byte)(((hex >> 8) & 0xFF) + (255 - ((hex >> 8) & 0xFF)) * k);
        byte b = (byte)((hex & 0xFF) + (255 - (hex & 0xFF)) * k);
        return ((uint)r << 16) | ((uint)g << 8) | b;
    }

    /// <summary>
    /// Alpha-blends straight RGBA source (sr, sg, sb, sa) over a packed premultiplied RGBA uint pixel.
    /// Blitz.Net Texture2D layout: R | (G &lt;&lt; 8) | (B &lt;&lt; 16) | (A &lt;&lt; 24).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint BlendOverPremul(uint dst, byte sr, byte sg, byte sb, byte sa)
    {
        if (sa == 0) return dst;
        if (sa == 255) return PackRgba(sr, sg, sb, 255);

        int dr = (int)(dst & 0xFF);
        int dg = (int)((dst >> 8) & 0xFF);
        int db = (int)((dst >> 16) & 0xFF);
        int da = (int)((dst >> 24) & 0xFF);

        int invA = 255 - sa;
        int outR = (sr * sa + dr * invA + 127) / 255;
        int outG = (sg * sa + dg * invA + 127) / 255;
        int outB = (sb * sa + db * invA + 127) / 255;
        int outA = sa + (da * invA + 127) / 255;
        return PackRgba(
            (byte)Math.Clamp(outR, 0, 255),
            (byte)Math.Clamp(outG, 0, 255),
            (byte)Math.Clamp(outB, 0, 255),
            (byte)Math.Clamp(outA, 0, 255));
    }
}
