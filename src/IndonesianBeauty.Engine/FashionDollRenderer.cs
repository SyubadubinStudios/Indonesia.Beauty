using System.Numerics;
using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;
using IndonesianBeauty.Core.Data;
using IndonesianBeauty.Core.Models;

namespace IndonesianBeauty.Engine;

/// <summary>
/// High-craft, memory-efficient 2D Anime Pastel Fashion Doll renderer for Blitz.Net.
/// Rasterizes anti-aliased cel-shaded character &amp; layered Nusantara fashion garments into a cached
/// 360x540 Texture2D whenever customization changes, then renders smoothly at 60 FPS with breathing motion,
/// natural eye-blinking, shimmer overlays, and real-time facial MakeupCanvasBuffer compositing!
/// </summary>
public sealed class FashionDollRenderer
{
    public const int DollWidth = 360;
    public const int DollHeight = 540;

    private readonly Texture2D _bodyGarmentCache;
    private readonly Texture2D _eyesOpenCache;
    private readonly Texture2D _eyesBlinkCache;
    private string _lastSignature = string.Empty;
    private int _lastBatikVersion = -1;

    // Face region in doll coordinates (360x540) where 256x256 MakeupCanvasBuffer maps cleanly!
    public static readonly Rect FaceMakeupRegion = new(118f, 66f, 124f, 124f);

    public FashionDollRenderer()
    {
        _bodyGarmentCache = new Texture2D(DollWidth, DollHeight) { Name = "FashionDollComposite" };
        _eyesOpenCache = new Texture2D(DollWidth, 210) { Name = "DollEyesOpen" };
        _eyesBlinkCache = new Texture2D(DollWidth, 210) { Name = "DollEyesBlink" };
    }

    public void Invalidate() => _lastSignature = string.Empty;

    public void DrawDoll(
        SpriteBatch batch,
        CharacterProfile character,
        EquippedLook look,
        MakeupState makeup,
        MakeupCanvasBuffer makeupBuffer,
        BatikCanvasBuffer batikBuffer,
        Vector2 centerBottom,
        float scale,
        float time,
        bool faceCloseUp = false)
    {
        EnsureCache(character, look, makeup, batikBuffer);

        // Smooth breathing & pose sway
        float breath = MathF.Sin(time * 2.5f);
        float swayX = character.Pose switch
        {
            PoseType.TwirlSparkle => MathF.Sin(time * 2.0f) * 7f,
            PoseType.RunwayHandOnHip => MathF.Sin(time * 1.6f) * 3.5f,
            _ => MathF.Sin(time * 1.25f) * 1.8f
        };
        float liftY = breath * 2.2f * scale;
        float scaleX = scale * (1f + breath * 0.008f);
        float scaleY = scale * (1f + breath * 0.011f);

        float drawW = DollWidth * scaleX;
        float drawH = DollHeight * scaleY;
        float x = centerBottom.X - drawW * 0.5f + swayX;
        float y = centerBottom.Y - drawH - liftY;

        // Soft ambient studio floor shadow (not drawn in close-up)
        if (!faceCloseUp)
        {
            batch.FillCircle(
                new Vector2(centerBottom.X, centerBottom.Y - 6f * scale),
                56f * scale,
                ColorUtil.FromRgb(0x6D4B5Du, 48));
        }

        // 1. Main layered cel-shaded doll + Nusantara garments
        batch.Draw(new TextureRegion(_bodyGarmentCache), new Rect(x, y, drawW, drawH), Color.White);

        // 2. Live interactive painted MakeupCanvasBuffer right onto the face!
        var makeupRect = new Rect(
            x + FaceMakeupRegion.X * scaleX,
            y + FaceMakeupRegion.Y * scaleY,
            FaceMakeupRegion.Width * scaleX,
            FaceMakeupRegion.Height * scaleY);
        batch.Draw(new TextureRegion(makeupBuffer.Texture), makeupRect, Color.White);

        // 3. Natural blinking anime eyes layer on top of eyeshadow/blush
        float blinkCycle = time % 3.8f;
        bool isBlinking = blinkCycle > 3.66f && blinkCycle < 3.79f;
        var eyesTex = isBlinking ? _eyesBlinkCache : _eyesOpenCache;
        batch.Draw(new TextureRegion(eyesTex), new Rect(x, y, drawW, eyesTex.Height * scaleY), Color.White);

        // 4. Subtle live glitter twinkle stars over garments/hair
        if (look.OutfitGlitter || look.HairGlitter || makeup.EyeGlitter)
        {
            DrawLiveGlitter(batch, x, y, scaleX, scaleY, time, look.OutfitGlitter, makeup.EyeGlitter);
        }
    }

    private static void DrawLiveGlitter(SpriteBatch batch, float ox, float oy, float sx, float sy, float time, bool outfitGlitter, bool eyeGlitter)
    {
        if (outfitGlitter)
        {
            ReadOnlySpan<(float X, float Y, float Phase)> pts =
            [
                (156, 260, 0.2f), (204, 282, 1.4f), (168, 355, 2.7f),
                (198, 392, 3.8f), (154, 430, 5.1f), (186, 318, 4.2f)
            ];
            for (int i = 0; i < pts.Length; i++)
            {
                float pulse = MathF.Max(0f, MathF.Sin(time * 4.5f + pts[i].Phase));
                if (pulse < 0.25f) continue;
                var pos = new Vector2(ox + pts[i].X * sx, oy + pts[i].Y * sy);
                float r = (3.5f + pulse * 4.5f) * sx;
                byte a = (byte)(pulse * 220);
                var col = ColorUtil.FromRgb(0xFFFDF0u, a);
                batch.DrawLine(pos - new Vector2(r, 0), pos + new Vector2(r, 0), col, 1.4f);
                batch.DrawLine(pos - new Vector2(0, r), pos + new Vector2(0, r), col, 1.4f);
            }
        }

        if (eyeGlitter)
        {
            float p = 0.5f + 0.5f * MathF.Sin(time * 5.6f);
            byte a = (byte)(p * 210);
            var col = ColorUtil.FromRgb(0xFFEBA8u, a);
            batch.FillCircle(new Vector2(ox + 150 * sx, oy + 123 * sy), 2.1f * sx, col);
            batch.FillCircle(new Vector2(ox + 210 * sx, oy + 123 * sy), 2.1f * sx, col);
        }
    }

    private void EnsureCache(CharacterProfile ch, EquippedLook look, MakeupState mk, BatikCanvasBuffer batik)
    {
        string sig = string.Concat(
            ch.SkinToneId, "|", ch.FaceShape, "|", ch.EyeShape, "|", ch.EyebrowShape, "|", ch.Expression, "|",
            ch.EyeColorHex, "|", ch.HasFreckles, "|", ch.HasDimples, "|", ch.HasBeautyMark, "|", ch.Pose, "|", ch.StyleMode, "|",
            look.HairId, "|", look.HairPrimaryHex, "|", look.HairHighlightHex, "|", look.HairOmbre, "|",
            look.TopId, "|", look.BottomId, "|", look.DressId, "|", look.OuterwearId, "|",
            look.ShoesId, "|", look.JewelryId, "|", look.HeadwearId, "|", look.HandheldId, "|",
            look.PrimaryOutfitHex, "|", look.SecondaryOutfitHex, "|", look.OutfitPattern, "|", look.UseCustomBatikOnGarment, "|",
            mk.EyeshadowHex, "|", (int)(mk.EyeshadowIntensity * 20), "|",
            mk.BlushHex, "|", (int)(mk.BlushIntensity * 20), "|",
            mk.LipstickHex, "|", (int)(mk.LipstickIntensity * 20), "|",
            mk.LipGloss, "|", mk.FaceGems);

        int batikVer = look.UseCustomBatikOnGarment ? batik.Version : -1;
        if (sig == _lastSignature && batikVer == _lastBatikVersion)
            return;

        _lastSignature = sig;
        _lastBatikVersion = batikVer;
        RebuildDollTextures(ch, look, mk, batik);
    }

    private void RebuildDollTextures(CharacterProfile ch, EquippedLook look, MakeupState mk, BatikCanvasBuffer batik)
    {
        _bodyGarmentCache.Clear(Color.Transparent);
        _eyesOpenCache.Clear(Color.Transparent);
        _eyesBlinkCache.Clear(Color.Transparent);

        var skin = NusantaraCatalog.FindSkinTone(ch.SkinToneId);
        var hairItem = NusantaraCatalog.FindItem(look.HairId);
        string hairStyle = hairItem?.SilhouetteKey ?? "sanggul";
        bool isHijab = hairStyle.StartsWith("hijab", StringComparison.OrdinalIgnoreCase);

        const float cx = 180f;
        uint outlineHex = ColorUtil.Darken(skin.ShadowHex, 0.42f);

        // 1. Hair Back (behind neck & body)
        if (!isHijab)
            DrawHairBack(_bodyGarmentCache, cx, hairStyle, look.HairPrimaryHex, look.HairHighlightHex, look.HairOmbre);
        else
            DrawHijabBack(_bodyGarmentCache, cx, look.HairPrimaryHex, look.HairHighlightHex);

        // 2. Outerwear back cape (if fairy-cape)
        var outerItem = NusantaraCatalog.FindItem(look.OuterwearId);
        if (outerItem?.SilhouetteKey == "fairy-cape")
            DrawFairyCapeBack(_bodyGarmentCache, cx, outerItem.DefaultPrimaryHex, outerItem.DefaultSecondaryHex);

        // 3. Body Silhouette (legs, arms, torso, neck) with cel-shading & soft anime outline
        DrawBodyBase(_bodyGarmentCache, cx, skin, outlineHex, ch.Pose);

        // 4. Shoes
        var shoesItem = NusantaraCatalog.FindItem(look.ShoesId);
        DrawShoes(_bodyGarmentCache, cx, shoesItem);

        // 5. Clothing Layers: Dress OR (Bottom + Top)
        var dressItem = NusantaraCatalog.FindItem(look.DressId);
        var bottomItem = NusantaraCatalog.FindItem(look.BottomId);
        var topItem = NusantaraCatalog.FindItem(look.TopId);
        var activePattern = look.UseCustomBatikOnGarment ? FabricPatternType.CustomBatik : look.OutfitPattern;

        if (dressItem is not null)
        {
            DrawDress(_bodyGarmentCache, cx, dressItem, look.PrimaryOutfitHex, look.SecondaryOutfitHex, activePattern, batik);
        }
        else
        {
            if (bottomItem is not null)
                DrawBottom(_bodyGarmentCache, cx, bottomItem, look.PrimaryOutfitHex, look.SecondaryOutfitHex, activePattern, batik);
            if (topItem is not null)
                DrawTop(_bodyGarmentCache, cx, topItem, look.PrimaryOutfitHex, look.SecondaryOutfitHex, activePattern, batik);
        }

        // 6. Outerwear front (Selendang sash / Ulos shawl / Bolero)
        if (outerItem is not null && outerItem.SilhouetteKey != "fairy-cape")
            DrawOuterwearFront(_bodyGarmentCache, cx, outerItem, batik);

        // 7. Jewelry (Brooch, Tiered Necklace, Beads, Choker)
        var jewelItem = NusantaraCatalog.FindItem(look.JewelryId);
        if (jewelItem is not null)
            DrawJewelry(_bodyGarmentCache, cx, jewelItem);

        // 8. Head & Face Base (5 Face Shapes + Skin Highlight + Blush + Eyeshadow + Nose + Lips + Freckles/Dimples)
        DrawHeadAndFaceBase(_bodyGarmentCache, cx, ch, skin, mk, outlineHex);

        // 9. Eyes & Eyebrows into separate blink-aware textures so eyes render crisp above live MakeupCanvasBuffer
        DrawEyesAndBrows(_eyesOpenCache, cx, ch, mk, look.HairPrimaryHex, blinking: false);
        DrawEyesAndBrows(_eyesBlinkCache, cx, ch, mk, look.HairPrimaryHex, blinking: true);

        // 10. Hair Front / Bangs or Hijab Front Drape
        if (isHijab)
            DrawHijabFront(_bodyGarmentCache, cx, look.HairPrimaryHex, look.HairHighlightHex);
        else
            DrawHairFront(_bodyGarmentCache, cx, hairStyle, look.HairPrimaryHex, look.HairHighlightHex);

        // 11. Headwear (Suntiang, Melati Garland, Kamboja, Tiara, Cenderawasih, Ribbon Bow, Hijab Pin)
        var headItem = NusantaraCatalog.FindItem(look.HeadwearId);
        if (headItem is not null)
            DrawHeadwear(_bodyGarmentCache, cx, headItem);

        // 12. Handheld Item (Batik Fan, Sketchbook, Rattan Bag, Floral Bouquet, Star Wand)
        var handItem = NusantaraCatalog.FindItem(look.HandheldId);
        if (handItem is not null)
            DrawHandheld(_bodyGarmentCache, cx, handItem);

        _bodyGarmentCache.MarkDirty(new RectI(0, 0, DollWidth, DollHeight));
        _eyesOpenCache.MarkDirty(new RectI(0, 0, DollWidth, _eyesOpenCache.Height));
        _eyesBlinkCache.MarkDirty(new RectI(0, 0, DollWidth, _eyesBlinkCache.Height));
    }

    // ------------------------------------------------------------------ Body & Face

    private static void DrawBodyBase(Texture2D tex, float cx, SkinTonePreset skin, uint outline, PoseType pose)
    {
        // Legs
        FillCapsule(tex, cx - 18f, 345f, cx - 15f, 494f, 12.5f, skin.BaseHex, outline, skin.ShadowHex);
        FillCapsule(tex, cx + 18f, 345f, cx + 15f, 494f, 12.5f, skin.BaseHex, outline, skin.ShadowHex);

        // Arms based on pose
        float leftElbowX = pose == PoseType.RunwayHandOnHip ? cx - 64f : cx - 49f;
        float leftHandX = pose == PoseType.RunwayHandOnHip ? cx - 34f : (pose == PoseType.NusantaraGreeting ? cx - 14f : cx - 54f);
        float leftHandY = pose == PoseType.RunwayHandOnHip ? 286f : (pose == PoseType.NusantaraGreeting ? 255f : 318f);

        float rightElbowX = pose == PoseType.TwirlSparkle ? cx + 66f : cx + 49f;
        float rightHandX = pose == PoseType.NusantaraGreeting ? cx + 14f : (pose == PoseType.TwirlSparkle ? cx + 76f : cx + 54f);
        float rightHandY = pose == PoseType.NusantaraGreeting ? 255f : (pose == PoseType.TwirlSparkle ? 245f : 318f);

        FillCapsule(tex, cx - 34f, 206f, leftElbowX, 260f, 8.8f, skin.BaseHex, outline, skin.ShadowHex);
        FillCapsule(tex, leftElbowX, 260f, leftHandX, leftHandY, 7.6f, skin.BaseHex, outline, skin.ShadowHex);
        FillDisc(tex, leftHandX, leftHandY + 4f, 8.2f, skin.BaseHex, outline);

        FillCapsule(tex, cx + 34f, 206f, rightElbowX, 260f, 8.8f, skin.BaseHex, outline, skin.ShadowHex);
        FillCapsule(tex, rightElbowX, 260f, rightHandX, rightHandY, 7.6f, skin.BaseHex, outline, skin.ShadowHex);
        FillDisc(tex, rightHandX, rightHandY + 4f, 8.2f, skin.BaseHex, outline);

        // Neck + collarbones
        FillCapsule(tex, cx, 166f, cx, 200f, 11.5f, skin.BaseHex, outline, skin.ShadowHex);
        FillEllipse(tex, cx, 178f, 11f, 5f, skin.ShadowHex, 120);

        // Torso & shoulders (graceful hourglass doll base)
        FillRoundedTrapezoid(tex, cx, 198f, 36f, 282f, 24f, skin.BaseHex, outline, skin.HighlightHex);
        FillRoundedTrapezoid(tex, cx, 280f, 25f, 355f, 36f, skin.BaseHex, outline, skin.ShadowHex);

        // Modest pastel inner slip (always child-friendly even if user switches items)
        FillRoundedTrapezoid(tex, cx, 212f, 29f, 342f, 33f, 0xFFF2F6u, 0xE6C2CEu, 0xFFFFFFu);
    }

    private static void DrawHeadAndFaceBase(Texture2D tex, float cx, CharacterProfile ch, SkinTonePreset skin, MakeupState mk, uint outline)
    {
        float headY = 122f;
        var (rx, ry, chin) = ch.FaceShape switch
        {
            FaceShape.Round => (51f, 50f, 0.14f),
            FaceShape.Heart => (49f, 52f, 0.28f),
            FaceShape.Square => (49f, 51f, 0.10f),
            FaceShape.Long => (45f, 56f, 0.22f),
            _ => (48f, 52f, 0.21f)
        };

        // Ears
        FillEllipse(tex, cx - rx + 2f, headY + 6f, 8f, 12f, skin.BaseHex, 255, outline);
        FillEllipse(tex, cx + rx - 2f, headY + 6f, 8f, 12f, skin.BaseHex, 255, outline);
        // Tiny golden earrings
        FillDisc(tex, cx - rx + 1f, headY + 17f, 3.6f, 0xE8BC58u, 0x9E7328u);
        FillDisc(tex, cx + rx - 1f, headY + 17f, 3.6f, 0xE8BC58u, 0x9E7328u);

        // Sculpted anime face SDF (wider cheeks, cute gentle chin)
        int x0 = (int)(cx - rx - 4), x1 = (int)(cx + rx + 4);
        int y0 = (int)(headY - ry - 4), y1 = (int)(headY + ry + 6);
        var pixels = tex.Pixels;
        var baseCol = ColorUtil.FromRgb(skin.BaseHex);
        var shadowCol = ColorUtil.FromRgb(skin.ShadowHex);
        var hiCol = ColorUtil.FromRgb(skin.HighlightHex);
        var outCol = ColorUtil.FromRgb(outline);

        for (int y = Math.Max(0, y0); y <= Math.Min(DollHeight - 1, y1); y++)
        {
            float ny = (y - headY) / ry;
            float taper = ny > 0 ? 1f - ny * ny * chin : 1f;
            float rowRx = rx * MathF.Max(0.45f, taper);
            int row = y * DollWidth;
            for (int x = Math.Max(0, x0); x <= Math.Min(DollWidth - 1, x1); x++)
            {
                float nx = (x - cx) / rowRx;
                float d = MathF.Sqrt(nx * nx + ny * ny);
                if (d > 1.035f) continue;

                if (d > 0.965f)
                {
                    float edge = Math.Clamp((1.035f - d) / 0.035f, 0f, 1f);
                    pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], outCol.R, outCol.G, outCol.B, (byte)(edge * 220));
                }
                else
                {
                    uint fill = baseCol.Packed;
                    if (ny > 0.65f || MathF.Abs(nx) > 0.78f)
                        fill = ColorUtil.LerpRgb(skin.BaseHex, skin.ShadowHex, 0.35f).Packed;
                    else if (ny < -0.15f && MathF.Abs(nx) < 0.45f)
                        fill = ColorUtil.LerpRgb(skin.BaseHex, skin.HighlightHex, 0.25f + mk.FoundationGlow * 0.25f).Packed;
                    pixels[row + x] = fill;
                }
            }
        }

        // Soft eyeshadow wash
        if (mk.EyeshadowIntensity > 0.05f)
        {
            byte a = (byte)(mk.EyeshadowIntensity * 135);
            FillSoftGlow(tex, cx - 22f, headY + 1f, 17f, 10f, mk.EyeshadowHex, a);
            FillSoftGlow(tex, cx + 22f, headY + 1f, 17f, 10f, mk.EyeshadowHex, a);
        }

        // Warm rosy blush cheeks
        if (mk.BlushIntensity > 0.05f)
        {
            byte ba = (byte)(mk.BlushIntensity * 115);
            FillSoftGlow(tex, cx - 27f, headY + 19f, 15f, 9f, mk.BlushHex, ba);
            FillSoftGlow(tex, cx + 27f, headY + 19f, 15f, 9f, mk.BlushHex, ba);
        }

        // Nose (delicate anime dot + highlight)
        FillDisc(tex, cx, headY + 18f, 1.8f, skin.ShadowHex);
        FillDisc(tex, cx - 1f, headY + 16.5f, 1.4f, skin.HighlightHex);

        // Freckles / Dimples / Beauty Mark
        if (ch.HasFreckles)
        {
            uint fr = ColorUtil.Darken(skin.ShadowHex, 0.25f);
            ReadOnlySpan<(float Dx, float Dy)> fpts = [(-24, 17), (-20, 20), (-29, 20), (24, 17), (20, 20), (29, 20)];
            foreach (var (dx, dy) in fpts) FillDisc(tex, cx + dx, headY + dy, 1.3f, fr);
        }
        if (ch.HasDimples)
        {
            FillDisc(tex, cx - 15f, headY + 31f, 1.6f, skin.ShadowHex);
            FillDisc(tex, cx + 15f, headY + 31f, 1.6f, skin.ShadowHex);
        }
        if (ch.HasBeautyMark)
        {
            FillDisc(tex, cx + 18f, headY + 25f, 1.8f, 0x4A2E24u);
        }

        // Lips & Expression
        DrawLips(tex, cx, headY + 31f, ch.Expression, mk);

        // Optional built-in Face Gems
        if (mk.FaceGems)
        {
            FillDisc(tex, cx - 34f, headY + 11f, 3.2f, 0xE6B95Cu);
            FillDisc(tex, cx - 34f, headY + 11f, 2.0f, 0xFFF4FAu);
            FillDisc(tex, cx + 34f, headY + 11f, 3.2f, 0xE6B95Cu);
            FillDisc(tex, cx + 34f, headY + 11f, 2.0f, 0xFFF4FAu);
        }
    }

    private static void DrawLips(Texture2D tex, float cx, float cy, ExpressionType expr, MakeupState mk)
    {
        uint lip = ColorUtil.LerpRgb(0xD88296u, mk.LipstickHex, Math.Clamp(mk.LipstickIntensity, 0.2f, 1f)).ToRgbUint();
        uint lipDark = ColorUtil.Darken(lip, 0.28f);

        switch (expr)
        {
            case ExpressionType.JoyfulSmile:
            case ExpressionType.StarryWonder:
                // Open happy anime smile
                FillEllipse(tex, cx, cy + 2f, 10f, 6.5f, lipDark, 255);
                FillEllipse(tex, cx, cy + 3.2f, 8.2f, 4.5f, 0xF79BB2u, 255);
                FillEllipse(tex, cx, cy - 0.8f, 8.5f, 2.5f, 0xFFFDFCu, 240);
                // Soft lip line
                FillEllipse(tex, cx - 3.5f, cy - 2.2f, 4.5f, 2.2f, lip, 220);
                FillEllipse(tex, cx + 3.5f, cy - 2.2f, 4.5f, 2.2f, lip, 220);
                break;

            case ExpressionType.ConfidentRunway:
                FillEllipse(tex, cx - 3.5f, cy - 1f, 5.5f, 2.8f, lip, 240);
                FillEllipse(tex, cx + 3.5f, cy - 1f, 5.5f, 2.8f, lip, 240);
                FillEllipse(tex, cx, cy + 2.5f, 8.5f, 3.5f, lip, 245);
                break;

            default:
                FillEllipse(tex, cx - 3.2f, cy - 0.5f, 4.8f, 2.4f, lip, 235);
                FillEllipse(tex, cx + 3.2f, cy - 0.5f, 4.8f, 2.4f, lip, 235);
                FillEllipse(tex, cx, cy + 2.2f, 7.2f, 3.0f, lip, 240);
                break;
        }

        if (mk.LipGloss)
        {
            FillEllipse(tex, cx - 2.5f, cy + 2.0f, 3.0f, 1.3f, 0xFFFFFFu, 195);
        }
    }

    private static void DrawEyesAndBrows(Texture2D tex, float cx, CharacterProfile ch, MakeupState mk, uint hairHex, bool blinking)
    {
        float eyeY = 127f;
        float sep = 21.5f;
        uint lashHex = mk.EyelinerHex;
        uint browHex = ColorUtil.Darken(hairHex, 0.15f);

        // Eyebrows
        float browArch = ch.EyebrowShape switch
        {
            EyebrowShape.RoyalCurve => 5.5f,
            EyebrowShape.Straight => 1.5f,
            _ => 3.5f
        };
        DrawCurveLine(tex, cx - sep - 11f, eyeY - 15f, cx - sep, eyeY - 15f - browArch, cx - sep + 10f, eyeY - 14f, 2.5f, browHex);
        DrawCurveLine(tex, cx + sep - 10f, eyeY - 14f, cx + sep, eyeY - 15f - browArch, cx + sep + 11f, eyeY - 15f, 2.5f, browHex);

        bool winkRight = ch.Expression == ExpressionType.PlayfulWink;
        DrawSingleEye(tex, cx - sep, eyeY, ch.EyeShape, ch.EyeColorHex, lashHex, blinking, isLeft: true);
        DrawSingleEye(tex, cx + sep, eyeY, ch.EyeShape, ch.EyeColorHex, lashHex, blinking || winkRight, isLeft: false);
    }

    private static void DrawSingleEye(Texture2D tex, float ex, float ey, EyeShape shape, uint irisHex, uint lashHex, bool closed, bool isLeft)
    {
        if (closed)
        {
            DrawCurveLine(tex, ex - 11f, ey + 1f, ex, ey + 5.5f, ex + 11f, ey + 1f, 2.8f, lashHex);
            return;
        }

        float rx = shape == EyeShape.Almond || shape == EyeShape.CatEyes ? 12.0f : 11.2f;
        float ry = shape == EyeShape.Monolid ? 8.2f : (shape == EyeShape.AnimeSparkle ? 11.4f : 10.2f);

        // Sclera
        FillEllipse(tex, ex, ey, rx, ry, 0xFFFDFCu, 255, ColorUtil.Darken(lashHex, 0.1f));
        // Subtle upper eye shadow
        FillEllipse(tex, ex, ey - ry * 0.45f, rx * 0.9f, ry * 0.4f, 0xE6DAE2u, 130);

        // Rich anime iris gradient
        float irisR = MathF.Min(rx, ry) * 0.78f;
        FillDisc(tex, ex, ey + 0.6f, irisR, ColorUtil.Darken(irisHex, 0.35f));
        FillDisc(tex, ex, ey + 0.8f, irisR * 0.84f, irisHex);
        FillEllipse(tex, ex, ey + 3.2f, irisR * 0.62f, irisR * 0.40f, ColorUtil.Lighten(irisHex, 0.42f), 220);

        // Pupil
        FillDisc(tex, ex, ey + 0.5f, irisR * 0.40f, 0x1D1318u);

        // Luminous anime dual catchlights
        FillDisc(tex, ex - irisR * 0.36f, ey - irisR * 0.34f, irisR * 0.32f, 0xFFFFFFu);
        FillDisc(tex, ex + irisR * 0.32f, ey + irisR * 0.34f, irisR * 0.16f, 0xFFF8F0u);

        // Sculpted upper eyelash wing
        float wingDir = isLeft ? -1f : 1f;
        float wingLift = shape == EyeShape.CatEyes ? -4.5f : -2.0f;
        DrawCurveLine(tex, ex - rx - 1f, ey - 1f, ex, ey - ry - 1.5f, ex + rx + 1f, ey - 1f, 3.2f, lashHex);
        DrawCurveLine(tex, ex + wingDir * rx, ey - 1f, ex + wingDir * (rx + 3.5f), ey + wingLift, ex + wingDir * (rx + 5f), ey + wingLift - 1f, 2.2f, lashHex);
    }

    // ------------------------------------------------------------------ Hair & Hijab

    private static void DrawHairBack(Texture2D tex, float cx, string style, uint primary, uint highlight, bool ombre)
    {
        uint dark = ColorUtil.Darken(primary, 0.32f);
        uint tip = ombre ? highlight : ColorUtil.Lighten(primary, 0.10f);

        switch (style)
        {
            case "sanggul":
            case "royal-bun":
                // Elegant Javanese/Royal bun behind crown & side
                FillEllipse(tex, cx + 38f, 134f, 25f, 30f, primary, 255, dark);
                FillEllipse(tex, cx + 36f, 128f, 16f, 18f, ColorUtil.Lighten(primary, 0.12f), 170);
                FillEllipse(tex, cx, 118f, 58f, 58f, primary, 255, dark);
                break;

            case "twin-tails":
                FillCapsule(tex, cx - 50f, 128f, cx - 74f, 275f, 20f, tip, dark, primary);
                FillCapsule(tex, cx + 50f, 128f, cx + 74f, 275f, 20f, tip, dark, primary);
                FillEllipse(tex, cx, 118f, 56f, 54f, primary, 255, dark);
                break;

            case "twin-braids":
                for (int i = 0; i < 6; i++)
                {
                    float by = 160f + i * 24f;
                    FillDisc(tex, cx - 44f - i * 1.5f, by, 13.5f - i * 0.6f, i > 3 ? tip : primary, dark);
                    FillDisc(tex, cx + 44f + i * 1.5f, by, 13.5f - i * 0.6f, i > 3 ? tip : primary, dark);
                }
                FillEllipse(tex, cx, 118f, 56f, 54f, primary, 255, dark);
                break;

            case "ponytail":
                FillCapsule(tex, cx, 85f, cx + 52f, 265f, 24f, tip, dark, primary);
                FillEllipse(tex, cx, 116f, 56f, 54f, primary, 255, dark);
                break;

            case "bob":
                FillRoundedTrapezoid(tex, cx, 95f, 56f, 192f, 64f, primary, dark, tip);
                break;

            case "curly-halo":
                for (int a = 0; a < 14; a++)
                {
                    float ang = MathF.PI + a * (MathF.PI / 13f);
                    float px = cx + MathF.Cos(ang) * 56f;
                    float py = 122f + MathF.Sin(ang) * 56f;
                    FillDisc(tex, px, py, 24f, primary, dark);
                }
                FillEllipse(tex, cx, 125f, 68f, 64f, primary, 255, dark);
                break;

            default:
                // Flowing Bali/Princess/Fantasy waves
                FillRoundedTrapezoid(tex, cx, 102f, 60f, 308f, 76f, primary, dark, tip);
                FillEllipse(tex, cx - 56f, 235f, 22f, 68f, tip, 255, dark);
                FillEllipse(tex, cx + 56f, 235f, 22f, 68f, tip, 255, dark);
                break;
        }
    }

    private static void DrawHairFront(Texture2D tex, float cx, string style, uint primary, uint highlight)
    {
        uint dark = ColorUtil.Darken(primary, 0.30f);
        uint sheen = ColorUtil.Lighten(highlight, 0.30f);

        // Elevated soft crown dome leaving forehead bright & open (just like Rodin Ayu & Kirana!)
        FillEllipse(tex, cx, 71f, 52f, 25f, primary, 255, dark);

        // Graceful center-parted side sweeps arching above temples (zero eyebrow occlusion!)
        DrawCurveLine(tex, cx - 2f, 70f, cx - 32f, 74f, cx - 49f, 114f, 17f, primary);
        DrawCurveLine(tex, cx + 2f, 70f, cx + 32f, 74f, cx + 49f, 114f, 17f, primary);

        // Delicate face-framing side tendrils beside ears
        FillCapsule(tex, cx - 49f, 108f, cx - 51f, 148f, 6.2f, primary, dark, highlight);
        FillCapsule(tex, cx + 49f, 108f, cx + 51f, 148f, 6.2f, primary, dark, highlight);

        // Soft wispy bangs for playful modern styles (kept well above eyebrows at y=90!)
        if (style is not ("sanggul" or "royal-bun"))
        {
            DrawCurveLine(tex, cx - 20f, 76f, cx - 24f, 88f, cx - 18f, 98f, 6f, primary);
            DrawCurveLine(tex, cx + 20f, 76f, cx + 24f, 88f, cx + 18f, 98f, 6f, primary);
        }

        // Curved anime hair halo sheen arc
        DrawCurveLine(tex, cx - 32f, 70f, cx - 18f, 64f, cx - 4f, 68f, 3.2f, sheen);
        DrawCurveLine(tex, cx + 4f, 68f, cx + 18f, 64f, cx + 32f, 70f, 3.2f, sheen);
    }

    private static void DrawHijabBack(Texture2D tex, float cx, uint hijabHex, uint trimHex)
    {
        uint shadow = ColorUtil.Darken(hijabHex, 0.22f);
        FillEllipse(tex, cx, 118f, 64f, 64f, hijabHex, 255, shadow);
        FillRoundedTrapezoid(tex, cx, 145f, 62f, 246f, 76f, hijabHex, shadow, ColorUtil.Lighten(hijabHex, 0.15f));
        // Graceful side drape
        FillCapsule(tex, cx + 48f, 162f, cx + 68f, 272f, 16f, hijabHex, shadow, trimHex);
    }

    private static void DrawHijabFront(Texture2D tex, float cx, uint hijabHex, uint trimHex)
    {
        uint shadow = ColorUtil.Darken(hijabHex, 0.24f);
        // Soft inner ciput band across forehead
        FillEllipse(tex, cx, 84f, 44f, 15f, 0xFFF7EEu, 255, 0xDEC9B8u);
        // Framing silk folds around face (never covering eyes/smile!)
        DrawCurveLine(tex, cx - 50f, 134f, cx - 42f, 74f, cx, 64f, 14f, hijabHex);
        DrawCurveLine(tex, cx + 50f, 134f, cx + 42f, 74f, cx, 64f, 14f, hijabHex);
        // Graceful chest drape under chin
        FillEllipse(tex, cx, 198f, 48f, 32f, hijabHex, 255, shadow);
        DrawCurveLine(tex, cx - 40f, 186f, cx, 218f, cx + 40f, 186f, 3.2f, shadow);
        // Golden brooch pin on shoulder
        FillDisc(tex, cx + 26f, 192f, 7.5f, trimHex, 0x9C7228u);
        FillDisc(tex, cx + 26f, 192f, 3.5f, 0xFFFDF5u);
    }

    // ------------------------------------------------------------------ Layered Nusantara Garments

    private static void DrawBottom(
        Texture2D tex, float cx, WardrobeItem item, uint primaryHex, uint secondaryHex, FabricPatternType pattern, BatikCanvasBuffer batik)
    {
        uint baseHex = item.DefaultPattern == FabricPatternType.Solid ? primaryHex : item.DefaultPrimaryHex;
        uint secHex = item.DefaultPattern == FabricPatternType.Solid ? secondaryHex : item.DefaultSecondaryHex;
        var pat = pattern == FabricPatternType.CustomBatik ? FabricPatternType.CustomBatik : item.DefaultPattern;

        switch (item.SilhouetteKey)
        {
            case "mini-pleats":
                FillPatternedTrapezoid(tex, cx, 286f, 30f, 382f, 58f, primaryHex, secondaryHex, pat, batik);
                // Crisp school/kawaii pleat lines
                for (int i = -3; i <= 3; i++)
                    DrawCurveLine(tex, cx + i * 8f, 288f, cx + i * 12f, 336f, cx + i * 15f, 380f, 1.8f, ColorUtil.Darken(primaryHex, 0.22f));
                break;

            case "flared-midi":
                FillPatternedTrapezoid(tex, cx, 286f, 28f, 444f, 68f, baseHex, secHex, pat, batik);
                break;

            default: // "kain-lilit" (classic Javanese/Balinese/Palembang/Songket Batik wrap skirt)
                FillPatternedTrapezoid(tex, cx, 286f, 29f, 476f, 44f, baseHex, secHex, pat, batik);
                // Elegant center wrap fold line & gold hem border
                DrawCurveLine(tex, cx + 6f, 290f, cx + 10f, 382f, cx + 14f, 475f, 2.2f, ColorUtil.Darken(baseHex, 0.30f));
                FillPatternedTrapezoid(tex, cx, 462f, 43f, 476f, 44f, secHex, 0xFFF4D6u, FabricPatternType.SongketGold, batik);
                break;
        }
    }

    private static void DrawTop(
        Texture2D tex, float cx, WardrobeItem item, uint primaryHex, uint secondaryHex, FabricPatternType pattern, BatikCanvasBuffer batik)
    {
        var pat = pattern == FabricPatternType.CustomBatik ? FabricPatternType.CustomBatik : item.DefaultPattern;
        uint outline = ColorUtil.Darken(primaryHex, 0.32f);

        switch (item.SilhouetteKey)
        {
            case "baju-bodo":
                // Iconic airy rectangular sheer Makassar Baju Bodo silhouette
                FillPatternedTrapezoid(tex, cx, 198f, 52f, 312f, 58f, primaryHex, secondaryHex, pat, batik, alpha: 225);
                FillPatternedTrapezoid(tex, cx, 198f, 52f, 210f, 54f, secondaryHex, 0xFFFDF4u, FabricPatternType.SongketGold, batik);
                break;

            case "baju-kurung":
                // Modest long Aceh / Minang Baju Kurung tunic + sleeves
                FillCapsule(tex, cx - 35f, 206f, cx - 54f, 306f, 11.5f, primaryHex, outline, secondaryHex);
                FillCapsule(tex, cx + 35f, 206f, cx + 54f, 306f, 11.5f, primaryHex, outline, secondaryHex);
                FillPatternedTrapezoid(tex, cx, 200f, 36f, 366f, 54f, primaryHex, secondaryHex, pat, batik);
                // Center vertical gold embroidery panel
                FillPatternedTrapezoid(tex, cx, 202f, 11f, 365f, 13f, secondaryHex, 0xFFFBF0u, FabricPatternType.SongketGold, batik);
                break;

            case "pastel-jacket":
                FillCapsule(tex, cx - 35f, 206f, cx - 53f, 302f, 12f, primaryHex, outline, secondaryHex);
                FillCapsule(tex, cx + 35f, 206f, cx + 53f, 302f, 12f, primaryHex, outline, secondaryHex);
                FillPatternedTrapezoid(tex, cx, 198f, 38f, 294f, 36f, primaryHex, secondaryHex, pat, batik);
                FillRoundedTrapezoid(tex, cx, 204f, 13f, 292f, 12f, 0xFFFDFCu, outline, 0xFFF2F6u);
                break;

            case "ethnic-vest":
                FillPatternedTrapezoid(tex, cx, 200f, 37f, 306f, 35f, primaryHex, secondaryHex, pat, batik);
                // Gold shoulder trim
                FillDisc(tex, cx - 32f, 206f, 9f, secondaryHex, outline);
                FillDisc(tex, cx + 32f, 206f, 9f, secondaryHex, outline);
                break;

            default:
                // Iconic Indonesian Kebaya (sleeves + sculpted bodice + graceful peplum tails)
                FillCapsule(tex, cx - 34f, 206f, cx - 52f, 304f, 10.5f, primaryHex, outline, ColorUtil.Lighten(primaryHex, 0.15f));
                FillCapsule(tex, cx + 34f, 206f, cx + 52f, 304f, 10.5f, primaryHex, outline, ColorUtil.Lighten(primaryHex, 0.15f));
                FillPatternedTrapezoid(tex, cx, 200f, 35f, 292f, 28f, primaryHex, secondaryHex, pat, batik);
                // Kebaya flared peplum front tails
                FillPatternedTrapezoid(tex, cx - 18f, 288f, 14f, 344f, 22f, primaryHex, secondaryHex, pat, batik);
                FillPatternedTrapezoid(tex, cx + 18f, 288f, 14f, 344f, 22f, primaryHex, secondaryHex, pat, batik);
                // Delicate V-neckline lace trim & kutubaru bodice panel
                FillRoundedTrapezoid(tex, cx, 212f, 14f, 288f, 12f, ColorUtil.Lighten(primaryHex, 0.18f), secondaryHex, 0xFFFDF9u);
                DrawCurveLine(tex, cx - 16f, 202f, cx - 13f, 248f, cx - 13f, 294f, 2.2f, secondaryHex);
                DrawCurveLine(tex, cx + 16f, 202f, cx + 13f, 248f, cx + 13f, 294f, 2.2f, secondaryHex);
                break;
        }
    }

    private static void DrawDress(
        Texture2D tex, float cx, WardrobeItem item, uint primaryHex, uint secondaryHex, FabricPatternType pattern, BatikCanvasBuffer batik)
    {
        var pat = pattern == FabricPatternType.CustomBatik ? FabricPatternType.CustomBatik : item.DefaultPattern;
        uint outline = ColorUtil.Darken(primaryHex, 0.30f);

        switch (item.SilhouetteKey)
        {
            case "ballgown":
                // Puff sleeves + royal bodice + sweeping princess ballgown skirt
                FillDisc(tex, cx - 38f, 212f, 16f, primaryHex, outline);
                FillDisc(tex, cx + 38f, 212f, 16f, primaryHex, outline);
                FillPatternedTrapezoid(tex, cx, 202f, 34f, 290f, 26f, primaryHex, secondaryHex, FabricPatternType.LaceBrocade, batik);
                FillPatternedTrapezoid(tex, cx, 288f, 28f, 480f, 108f, primaryHex, secondaryHex, pat, batik);
                // Waist golden sash & bow
                FillRoundedTrapezoid(tex, cx, 280f, 28f, 296f, 30f, secondaryHex, ColorUtil.Darken(secondaryHex, 0.3f), 0xFFF6DCu);
                FillDisc(tex, cx, 288f, 8f, 0xFFF6DCu, ColorUtil.Darken(secondaryHex, 0.3f));
                break;

            case "modest-gown":
                FillCapsule(tex, cx - 35f, 206f, cx - 54f, 312f, 12f, primaryHex, outline, secondaryHex);
                FillCapsule(tex, cx + 35f, 206f, cx + 54f, 312f, 12f, primaryHex, outline, secondaryHex);
                FillPatternedTrapezoid(tex, cx, 200f, 36f, 482f, 76f, primaryHex, secondaryHex, pat, batik);
                FillPatternedTrapezoid(tex, cx, 202f, 12f, 480f, 18f, secondaryHex, 0xFFFDF4u, FabricPatternType.SongketGold, batik);
                break;

            case "sundress":
                FillPatternedTrapezoid(tex, cx, 206f, 30f, 288f, 26f, primaryHex, secondaryHex, pat, batik);
                FillPatternedTrapezoid(tex, cx, 286f, 28f, 430f, 76f, primaryHex, secondaryHex, pat, batik);
                FillRoundedTrapezoid(tex, cx, 282f, 28f, 294f, 30f, secondaryHex, outline, 0xFFFDF8u);
                break;

            default: // "a-line-couture"
                FillPatternedTrapezoid(tex, cx, 202f, 34f, 288f, 26f, primaryHex, secondaryHex, pat, batik);
                FillPatternedTrapezoid(tex, cx, 286f, 28f, 474f, 74f, primaryHex, secondaryHex, pat, batik);
                FillRoundedTrapezoid(tex, cx, 282f, 27f, 295f, 29f, secondaryHex, outline, 0xFFF8E4u);
                break;
        }
    }

    private static void DrawFairyCapeBack(Texture2D tex, float cx, uint primary, uint gold)
    {
        FillRoundedTrapezoid(tex, cx, 204f, 42f, 445f, 114f, primary, gold, 0xFFFDFCu, alpha: 165);
    }

    private static void DrawOuterwearFront(Texture2D tex, float cx, WardrobeItem item, BatikCanvasBuffer batik)
    {
        uint c1 = item.DefaultPrimaryHex;
        uint c2 = item.DefaultSecondaryHex;
        switch (item.SilhouetteKey)
        {
            case "selendang":
                // Flowing Balinese/Javanese waist silk sash & hanging drape
                FillRoundedTrapezoid(tex, cx, 278f, 31f, 298f, 32f, c1, ColorUtil.Darken(c1, 0.25f), c2);
                FillPatternedTrapezoid(tex, cx + 26f, 294f, 12f, 428f, 22f, c1, c2, FabricPatternType.SongketGold, batik, alpha: 235);
                FillDisc(tex, cx + 20f, 288f, 8.5f, c2, 0x9B7028u);
                break;

            case "shawl":
                // Diagonal Ulos / Songket ceremonial shoulder shawl
                FillCapsule(tex, cx - 32f, 204f, cx + 24f, 368f, 13f, c1, ColorUtil.Darken(c1, 0.35f), c2);
                break;

            case "bolero":
                FillPatternedTrapezoid(tex, cx - 22f, 202f, 16f, 258f, 14f, c1, c2, item.DefaultPattern, batik);
                FillPatternedTrapezoid(tex, cx + 22f, 202f, 16f, 258f, 14f, c1, c2, item.DefaultPattern, batik);
                break;
        }
    }

    private static void DrawShoes(Texture2D tex, float cx, WardrobeItem? item)
    {
        uint c1 = item?.DefaultPrimaryHex ?? 0xEBC986u;
        uint c2 = item?.DefaultSecondaryHex ?? 0xFFF3D6u;
        uint dark = ColorUtil.Darken(c1, 0.32f);

        FillEllipse(tex, cx - 16f, 502f, 13f, 16f, c1, 255, dark);
        FillEllipse(tex, cx + 16f, 502f, 13f, 16f, c1, 255, dark);
        // Decorative pearl / gold toe motif
        FillDisc(tex, cx - 16f, 506f, 4.2f, c2, dark);
        FillDisc(tex, cx + 16f, 506f, 4.2f, c2, dark);
    }

    private static void DrawJewelry(Texture2D tex, float cx, WardrobeItem item)
    {
        uint c1 = item.DefaultPrimaryHex;
        uint c2 = item.DefaultSecondaryHex;
        uint outline = ColorUtil.Darken(c1, 0.35f);

        switch (item.SilhouetteKey)
        {
            case "tiered-gold":
                DrawCurveLine(tex, cx - 22f, 198f, cx, 224f, cx + 22f, 198f, 3.6f, c1);
                DrawCurveLine(tex, cx - 17f, 206f, cx, 236f, cx + 17f, 206f, 3.0f, c1);
                FillDisc(tex, cx, 238f, 5.5f, c2, outline);
                break;

            case "beaded":
                for (int i = -4; i <= 4; i++)
                {
                    float t = i / 4f;
                    float bx = cx + t * 22f;
                    float by = 200f + (1f - t * t) * 20f;
                    FillDisc(tex, bx, by, 4.2f, (i & 1) == 0 ? c1 : c2, outline);
                }
                break;

            case "ribbon-choker":
                FillRoundedTrapezoid(tex, cx, 186f, 13f, 193f, 13f, c1, outline, c2);
                FillDisc(tex, cx, 191f, 5f, c2, outline);
                break;

            default: // "brooch-pearl" / "pendant"
                FillDisc(tex, cx, 226f, 8.5f, c1, outline);
                FillDisc(tex, cx, 226f, 4.2f, c2);
                FillDisc(tex, cx, 238f, 4.0f, c2, outline);
                FillDisc(tex, cx - 7f, 235f, 2.8f, c2, outline);
                FillDisc(tex, cx + 7f, 235f, 2.8f, c2, outline);
                break;
        }
    }

    private static void DrawHeadwear(Texture2D tex, float cx, WardrobeItem item)
    {
        uint c1 = item.DefaultPrimaryHex;
        uint c2 = item.DefaultSecondaryHex;
        uint outline = ColorUtil.Darken(c1, 0.35f);

        switch (item.SilhouetteKey)
        {
            case "suntiang":
                // Radiant fan-like Minangkabau golden Suntiang crown!
                for (int i = -5; i <= 5; i++)
                {
                    float ang = -MathF.PI * 0.5f + i * 0.21f;
                    float tipX = cx + MathF.Cos(ang) * 62f;
                    float tipY = 82f + MathF.Sin(ang) * 56f;
                    FillCapsule(tex, cx + i * 6f, 68f, tipX, tipY, 5.5f, c1, outline, 0xFFF4C8u);
                    FillDisc(tex, tipX, tipY, 6.2f, (i & 1) == 0 ? c1 : c2, outline);
                }
                FillEllipse(tex, cx, 66f, 42f, 11f, c1, 255, outline);
                break;

            case "tiara":
                DrawCurveLine(tex, cx - 34f, 70f, cx, 50f, cx + 34f, 70f, 5f, c1);
                FillDisc(tex, cx, 52f, 8.5f, c1, outline);
                FillDisc(tex, cx, 52f, 4.5f, c2);
                FillDisc(tex, cx - 20f, 60f, 5.5f, c1, outline);
                FillDisc(tex, cx + 20f, 60f, 5.5f, c1, outline);
                break;

            case "feather-crown":
                for (int i = -3; i <= 3; i++)
                {
                    float ang = -MathF.PI * 0.5f + i * 0.24f;
                    FillCapsule(tex, cx + i * 8f, 68f, cx + MathF.Cos(ang) * 58f, 74f + MathF.Sin(ang) * 52f, 6.5f, (i & 1) == 0 ? c1 : c2, outline, 0xFFFDF0u);
                }
                FillRoundedTrapezoid(tex, cx, 66f, 44f, 76f, 46f, c2, outline, c1);
                break;

            case "flower-pin":
                // Frangipani Kamboja or Hibiscus blossom beside ear
                DrawBlossom(tex, cx + 44f, 102f, 13f, c1, c2);
                break;

            case "ribbon-bow":
                FillEllipse(tex, cx - 18f, 62f, 17f, 11f, c1, 255, outline);
                FillEllipse(tex, cx + 18f, 62f, 17f, 11f, c1, 255, outline);
                FillDisc(tex, cx, 62f, 7.5f, c2, outline);
                break;

            case "hijab-pin":
                DrawBlossom(tex, cx + 32f, 106f, 10f, c1, c2);
                break;

            default: // "melati-garland"
                // Iconic white Javanese Melati flowers framing the sanggul & crown
                for (int i = 0; i < 6; i++)
                {
                    float fx = cx + 46f + MathF.Sin(i * 0.55f) * 8f;
                    float fy = 98f + i * 13f;
                    DrawBlossom(tex, fx, fy, 7.5f, c1, c2);
                }
                // Delicate golden cunduk mentul hairpin
                FillCapsule(tex, cx + 30f, 76f, cx + 44f, 48f, 1.8f, c2, outline, c2);
                DrawBlossom(tex, cx + 45f, 46f, 7.2f, c2, 0xFFFDF5u);
                break;
        }
    }

    private static void DrawHandheld(Texture2D tex, float cx, WardrobeItem item)
    {
        uint c1 = item.DefaultPrimaryHex;
        uint c2 = item.DefaultSecondaryHex;
        uint outline = ColorUtil.Darken(c1, 0.32f);

        switch (item.SilhouetteKey)
        {
            case "fan":
                // Folding silk Batik fan held gracefully by right hand
                float fx = cx + 62f, fy = 312f;
                for (int i = -4; i <= 4; i++)
                {
                    float a = -MathF.PI * 0.55f + i * 0.19f;
                    FillCapsule(tex, fx, fy, fx + MathF.Cos(a) * 40f, fy + MathF.Sin(a) * 40f, 6.2f, (i & 1) == 0 ? c1 : c2, outline, 0xFFFDF6u);
                }
                FillDisc(tex, fx, fy, 6f, c2, outline);
                break;

            case "sketchbook":
                FillRoundedTrapezoid(tex, cx - 44f, 294f, 22f, 344f, 22f, c1, outline, c2);
                FillDisc(tex, cx - 44f, 318f, 7f, c2);
                break;

            case "round-bag":
                DrawCurveLine(tex, cx - 54f, 318f, cx - 58f, 300f, cx - 64f, 318f, 2.5f, outline);
                FillDisc(tex, cx - 60f, 344f, 22f, c1, outline);
                FillDisc(tex, cx - 60f, 344f, 14f, c2);
                break;

            case "bouquet":
                FillRoundedTrapezoid(tex, cx + 56f, 306f, 14f, 340f, 6f, 0xA8C89Au, 0x628258u, 0xCFE4C4u);
                DrawBlossom(tex, cx + 50f, 296f, 9f, c1, c2);
                DrawBlossom(tex, cx + 64f, 298f, 8.5f, c2, c1);
                DrawBlossom(tex, cx + 56f, 286f, 9f, 0xFFFDF8u, 0xF4C862u);
                break;

            case "wand":
                FillCapsule(tex, cx + 56f, 326f, cx + 76f, 250f, 2.8f, c1, outline, 0xFFF6D6u);
                DrawBlossom(tex, cx + 78f, 246f, 11f, c1, c2);
                break;
        }
    }

    // ------------------------------------------------------------------ Procedural Pattern Rasterizer

    private static void FillPatternedTrapezoid(
        Texture2D tex, float cx, float yTop, float halfTop, float yBot, float halfBot,
        uint primaryHex, uint secondaryHex, FabricPatternType pattern, BatikCanvasBuffer batik, byte alpha = 255)
    {
        uint outlineHex = ColorUtil.Darken(primaryHex, 0.34f);
        var outCol = ColorUtil.FromRgb(outlineHex);
        var batikPixels = batik.Texture.Pixels;
        var pixels = tex.Pixels;

        int iy0 = Math.Max(0, (int)MathF.Floor(yTop));
        int iy1 = Math.Min(DollHeight - 1, (int)MathF.Ceiling(yBot));
        float h = MathF.Max(1f, yBot - yTop);

        for (int y = iy0; y <= iy1; y++)
        {
            float v = (y - yTop) / h;
            float hw = halfTop + (halfBot - halfTop) * v;
            int ix0 = Math.Max(0, (int)MathF.Floor(cx - hw - 2));
            int ix1 = Math.Min(DollWidth - 1, (int)MathF.Ceiling(cx + hw + 2));
            int row = y * DollWidth;

            for (int x = ix0; x <= ix1; x++)
            {
                float dx = MathF.Abs(x - cx);
                if (dx > hw + 1.4f) continue;

                if (dx > hw - 1.1f || y == iy0 || y == iy1)
                {
                    pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], outCol.R, outCol.G, outCol.B, (byte)(alpha * 0.85f));
                    continue;
                }

                uint sample = SamplePattern(x, y, primaryHex, secondaryHex, pattern, batikPixels);
                // Cylindrical cloth shading across body width
                float u = dx / MathF.Max(1f, hw);
                if (u > 0.68f) sample = ColorUtil.Darken(sample, (u - 0.68f) * 0.45f);
                else if (u < 0.25f) sample = ColorUtil.Lighten(sample, (0.25f - u) * 0.22f);

                byte r = (byte)((sample >> 16) & 0xFF);
                byte g = (byte)((sample >> 8) & 0xFF);
                byte b = (byte)(sample & 0xFF);
                pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], r, g, b, alpha);
            }
        }
    }

    private static uint SamplePattern(int x, int y, uint c1, uint c2, FabricPatternType pattern, ReadOnlySpan<uint> batikPixels)
    {
        switch (pattern)
        {
            case FabricPatternType.CustomBatik:
            {
                int bx = ((x * 2) % BatikCanvasBuffer.Size + BatikCanvasBuffer.Size) % BatikCanvasBuffer.Size;
                int by = ((y * 2) % BatikCanvasBuffer.Size + BatikCanvasBuffer.Size) % BatikCanvasBuffer.Size;
                uint c = batikPixels[by * BatikCanvasBuffer.Size + bx];
                byte r = (byte)(c & 0xFF);
                byte g = (byte)((c >> 8) & 0xFF);
                byte b = (byte)((c >> 16) & 0xFF);
                return ((uint)r << 16) | ((uint)g << 8) | b;
            }
            case FabricPatternType.BatikParang:
            {
                float w = MathF.Sin((x + y) * 0.24f) + 0.35f * MathF.Sin((x - y) * 0.36f);
                return MathF.Abs(w) < 0.30f ? c2 : (MathF.Abs(w - 0.68f) < 0.14f ? ColorUtil.Lighten(c2, 0.35f) : c1);
            }
            case FabricPatternType.BatikKawung:
            {
                int gx = ((x % 24) - 12);
                int gy = ((y % 24) - 12);
                int d2 = gx * gx + gy * gy;
                if (d2 is >= 34 and <= 64) return c2;
                if (d2 <= 9) return ColorUtil.Lighten(c2, 0.45f);
                return c1;
            }
            case FabricPatternType.BatikMegaMendung:
            {
                float wave = MathF.Sin(x * 0.19f + MathF.Sin(y * 0.14f) * 2.2f);
                return wave > 0.38f ? c2 : (wave > 0.12f ? ColorUtil.Lighten(c2, 0.32f) : c1);
            }
            case FabricPatternType.SongketGold:
            {
                int gx = Math.Abs((x % 16) - 8);
                int gy = Math.Abs((y % 16) - 8);
                int m = gx + gy;
                if (m is 6 or 7 || (y % 16) == 0) return c2;
                if (m <= 2) return ColorUtil.Lighten(c2, 0.4f);
                return c1;
            }
            case FabricPatternType.UlosBatak:
            {
                int row = y % 20;
                if (row is 0 or 1 or 10) return c2;
                if (row is 4 or 5 && ((x / 4) & 1) == 0) return 0xFFF5E6u;
                return c1;
            }
            case FabricPatternType.TenunIkat:
            {
                int stripe = y % 26;
                if (stripe is >= 10 and <= 15 && (((x + stripe) / 3) & 1) == 0) return c2;
                if (stripe is 2 or 22) return ColorUtil.Lighten(c2, 0.35f);
                return c1;
            }
            case FabricPatternType.DayakBeads:
            {
                int gx = Math.Abs((x % 18) - 9);
                int gy = Math.Abs((y % 18) - 9);
                if (gx + gy == 7) return c2;
                if (gx + gy <= 3) return 0xFFFDF2u;
                return c1;
            }
            case FabricPatternType.Sasirangan:
            {
                float s = MathF.Sin(x * 0.16f + MathF.Cos(y * 0.12f) * 2.5f);
                return s > 0.25f ? c2 : c1;
            }
            case FabricPatternType.PapuaMotif:
            {
                int gx = x % 22, gy = y % 22;
                if (Math.Abs(gx - gy) <= 2 || Math.Abs((21 - gx) - gy) <= 2) return c2;
                return c1;
            }
            case FabricPatternType.LaceBrocade:
            {
                int d = ((x % 12) - 6) * ((x % 12) - 6) + ((y % 12) - 6) * ((y % 12) - 6);
                return d is >= 10 and <= 18 ? ColorUtil.Lighten(c1, 0.28f) : c1;
            }
            case FabricPatternType.GlitterTulle:
            {
                int h = (x * 73856093 ^ y * 19349663) & 255;
                return h > 246 ? 0xFFFDF8u : (h < 10 ? c2 : c1);
            }
            default:
                return c1;
        }
    }

    // ------------------------------------------------------------------ Anti-Aliased SDF Drawing Helpers

    private static void DrawBlossom(Texture2D tex, float cx, float cy, float r, uint petalHex, uint centerHex)
    {
        uint outline = ColorUtil.Darken(petalHex, 0.25f);
        for (int p = 0; p < 5; p++)
        {
            float a = p * MathF.PI * 2f / 5f - MathF.PI * 0.5f;
            FillDisc(tex, cx + MathF.Cos(a) * r * 0.58f, cy + MathF.Sin(a) * r * 0.58f, r * 0.48f, petalHex, outline);
        }
        FillDisc(tex, cx, cy, r * 0.34f, centerHex);
    }

    private static void FillDisc(Texture2D tex, float cx, float cy, float r, uint fillHex, uint? outlineHex = null)
        => FillEllipse(tex, cx, cy, r, r, fillHex, 255, outlineHex);

    private static void FillEllipse(Texture2D tex, float cx, float cy, float rx, float ry, uint fillHex, byte alpha = 255, uint? outlineHex = null)
    {
        int x0 = Math.Max(0, (int)MathF.Floor(cx - rx - 2));
        int x1 = Math.Min(tex.Width - 1, (int)MathF.Ceiling(cx + rx + 2));
        int y0 = Math.Max(0, (int)MathF.Floor(cy - ry - 2));
        int y1 = Math.Min(tex.Height - 1, (int)MathF.Ceiling(cy + ry + 2));

        byte fr = (byte)((fillHex >> 16) & 0xFF), fg = (byte)((fillHex >> 8) & 0xFF), fb = (byte)(fillHex & 0xFF);
        byte or_ = 0, og = 0, ob = 0;
        if (outlineHex.HasValue)
        {
            or_ = (byte)((outlineHex.Value >> 16) & 0xFF);
            og = (byte)((outlineHex.Value >> 8) & 0xFF);
            ob = (byte)(outlineHex.Value & 0xFF);
        }

        float invRx = 1f / MathF.Max(0.5f, rx);
        float invRy = 1f / MathF.Max(0.5f, ry);
        var pixels = tex.Pixels;

        for (int y = y0; y <= y1; y++)
        {
            float ny = (y - cy) * invRy;
            int row = y * tex.Width;
            for (int x = x0; x <= x1; x++)
            {
                float nx = (x - cx) * invRx;
                float d = MathF.Sqrt(nx * nx + ny * ny);
                if (d > 1.06f) continue;

                if (outlineHex.HasValue && d > 0.88f)
                {
                    float cov = Math.Clamp((1.06f - d) / 0.08f, 0f, 1f);
                    pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], or_, og, ob, (byte)(cov * alpha));
                }
                else
                {
                    float cov = Math.Clamp((1.0f - d) / 0.08f, 0f, 1f);
                    pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], fr, fg, fb, (byte)(cov * alpha));
                }
            }
        }
    }

    private static void FillSoftGlow(Texture2D tex, float cx, float cy, float rx, float ry, uint hex, byte maxAlpha)
    {
        int x0 = Math.Max(0, (int)(cx - rx - 1)), x1 = Math.Min(tex.Width - 1, (int)(cx + rx + 1));
        int y0 = Math.Max(0, (int)(cy - ry - 1)), y1 = Math.Min(tex.Height - 1, (int)(cy + ry + 1));
        byte sr = (byte)((hex >> 16) & 0xFF), sg = (byte)((hex >> 8) & 0xFF), sb = (byte)(hex & 0xFF);
        var pixels = tex.Pixels;
        for (int y = y0; y <= y1; y++)
        {
            float ny = (y - cy) / MathF.Max(1f, ry);
            int row = y * tex.Width;
            for (int x = x0; x <= x1; x++)
            {
                float nx = (x - cx) / MathF.Max(1f, rx);
                float d = MathF.Sqrt(nx * nx + ny * ny);
                if (d >= 1f) continue;
                float f = (1f - d) * (1f - d);
                pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], sr, sg, sb, (byte)(f * maxAlpha));
            }
        }
    }

    private static void FillRoundedTrapezoid(
        Texture2D tex, float cx, float yTop, float halfTop, float yBot, float halfBot,
        uint baseHex, uint outlineHex, uint hiHex, byte alpha = 255)
    {
        var pixels = tex.Pixels;
        int iy0 = Math.Max(0, (int)MathF.Floor(yTop));
        int iy1 = Math.Min(tex.Height - 1, (int)MathF.Ceiling(yBot));
        float h = MathF.Max(1f, yBot - yTop);

        byte or_ = (byte)((outlineHex >> 16) & 0xFF), og = (byte)((outlineHex >> 8) & 0xFF), ob = (byte)(outlineHex & 0xFF);
        for (int y = iy0; y <= iy1; y++)
        {
            float v = (y - yTop) / h;
            float hw = halfTop + (halfBot - halfTop) * v;
            int ix0 = Math.Max(0, (int)MathF.Floor(cx - hw - 2));
            int ix1 = Math.Min(tex.Width - 1, (int)MathF.Ceiling(cx + hw + 2));
            int row = y * tex.Width;

            for (int x = ix0; x <= ix1; x++)
            {
                float dx = MathF.Abs(x - cx);
                if (dx > hw + 1.2f) continue;
                if (dx > hw - 1.1f)
                {
                    pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], or_, og, ob, alpha);
                }
                else
                {
                    float u = dx / MathF.Max(1f, hw);
                    var c = u < 0.35f ? ColorUtil.LerpRgb(baseHex, hiHex, (0.35f - u) * 0.65f) : ColorUtil.FromRgb(baseHex);
                    pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], c.R, c.G, c.B, alpha);
                }
            }
        }
    }

    private static void FillCapsule(Texture2D tex, float x0, float y0, float x1, float y1, float r, uint fillHex, uint outlineHex, uint shadeHex)
    {
        float minX = MathF.Min(x0, x1) - r - 2, maxX = MathF.Max(x0, x1) + r + 2;
        float minY = MathF.Min(y0, y1) - r - 2, maxY = MathF.Max(y0, y1) + r + 2;
        int ix0 = Math.Max(0, (int)minX), ix1 = Math.Min(tex.Width - 1, (int)maxX);
        int iy0 = Math.Max(0, (int)minY), iy1 = Math.Min(tex.Height - 1, (int)maxY);

        float dx = x1 - x0, dy = y1 - y0;
        float len2 = MathF.Max(0.001f, dx * dx + dy * dy);
        var pixels = tex.Pixels;
        byte fr = (byte)((fillHex >> 16) & 0xFF), fg = (byte)((fillHex >> 8) & 0xFF), fb = (byte)(fillHex & 0xFF);
        byte sr = (byte)((shadeHex >> 16) & 0xFF), sg = (byte)((shadeHex >> 8) & 0xFF), sb = (byte)(shadeHex & 0xFF);
        byte or_ = (byte)((outlineHex >> 16) & 0xFF), og = (byte)((outlineHex >> 8) & 0xFF), ob = (byte)(outlineHex & 0xFF);

        for (int y = iy0; y <= iy1; y++)
        {
            int row = y * tex.Width;
            for (int x = ix0; x <= ix1; x++)
            {
                float t = Math.Clamp(((x - x0) * dx + (y - y0) * dy) / len2, 0f, 1f);
                float px = x0 + dx * t;
                float py = y0 + dy * t;
                float dist = MathF.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
                if (dist > r + 1.3f) continue;

                if (dist > r - 1.1f)
                {
                    float cov = Math.Clamp((r + 1.3f - dist) / 1.2f, 0f, 1f);
                    pixels[row + x] = ColorUtil.BlendOverPremul(pixels[row + x], or_, og, ob, (byte)(cov * 235));
                }
                else if (dist > r * 0.62f)
                {
                    pixels[row + x] = ColorUtil.PackRgba(sr, sg, sb, 255);
                }
                else
                {
                    pixels[row + x] = ColorUtil.PackRgba(fr, fg, fb, 255);
                }
            }
        }
    }

    private static void DrawCurveLine(Texture2D tex, float x0, float y0, float cx, float cy, float x1, float y1, float thickness, uint hex)
    {
        int steps = 22;
        float r = thickness * 0.5f;
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float u = 1f - t;
            float x = u * u * x0 + 2 * u * t * cx + t * t * x1;
            float y = u * u * y0 + 2 * u * t * cy + t * t * y1;
            FillDisc(tex, x, y, r, hex);
        }
    }
}

internal static class ColorExtensions
{
    public static uint ToRgbUint(this Color c) => ((uint)c.R << 16) | ((uint)c.G << 8) | c.B;
}
