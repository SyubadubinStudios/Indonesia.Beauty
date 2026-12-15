using System.Numerics;
using Blitz.Net;
using Blitz.Net.Graphics;
using Blitz.Net.Input;
using Blitz.Net.Mathematics;
using IndonesianBeauty.Core.Data;
using IndonesianBeauty.Core.Models;

namespace IndonesianBeauty.Engine;

public enum StageMode
{
    HomeShowcase,
    CharacterStudio,
    MakeupStudio,
    DressUpStudio,
    BatikStudio,
    RunwayShow,
    PhotoMagazine,
    NailSalon,
    CreditsStage
}

public enum LightingPreset
{
    SoftAtelier,
    GoldenSunrise,
    SakuraDream,
    RoyalSpotlight
}

/// <summary>
/// Primary Blitz.Net 2D Game powering every live visual stage of Indonesian Beauty:
/// animated sprite-gen showcase dolls, customizable cel-shaded fashion doll, interactive brush makeup canvas,
/// interactive canting Batik fabric studio, Nail Art Salon, Runway Show with spotlights &amp; confetti,
/// Indonesian Beauty Magazine Photo Studio, and the Syubadubin Studios side-scrolling credits ribbon.
/// </summary>
public sealed class IndonesianBeautyGame : Game
{
    public const int StageWidth = 840;
    public const int StageHeight = 700;

    private readonly AssetCache _assets;
    private readonly FashionDollRenderer _dollRenderer = new();
    private readonly VfxParticlePool _particles = new(280);
    private readonly MakeupCanvasBuffer _makeupBuffer = new();
    private readonly BatikCanvasBuffer _batikBuffer = new();
    private readonly NailArtCanvasBuffer _nailBuffer = new();

    private bool _isPainting;
    private Vector2 _lastPaintCanvasPos;
    private float _runwayProgress = 1f;
    private float _flashAlpha;
    private float _creditsScrollX;
    private float _stageTime;

    public IndonesianBeautyGame(PlayerProfile profile, AssetCache? sharedAssets = null)
        : base(new GameSettings
        {
            Title = "Indonesian Beauty — Syubadubin Studios",
            Width = StageWidth,
            Height = StageHeight,
            FixedUpdateHz = 60,
            ClearColor = ColorUtil.FromRgb(0xFFF6F2u)
        })
    {
        Profile = profile;
        _assets = sharedAssets ?? new AssetCache();
    }

    public PlayerProfile Profile { get; set; }
    public StageMode Mode { get; set; } = StageMode.HomeShowcase;
    public string ActiveBackdropId { get; set; } = "hero-boutique";
    public LightingPreset Lighting { get; set; } = LightingPreset.SoftAtelier;
    public bool ShowCollectorDollInPhoto { get; set; }
    public string CollectorDollId { get; set; } = "ayu";
    public bool MagazineFrameEnabled { get; set; } = true;
    public string MagazineHeadline { get; set; } = "NUSANTARA COUTURE ISSUE";
    public string MagazineSubline { get; set; } = "SYUBADUBIN STUDIOS  *  ARIANA MISCHA FADHILA";
    public bool IsIndonesian { get; set; } = true;

    // Interactive Makeup Brush state
    public MakeupToolType ActiveMakeupTool { get; set; } = MakeupToolType.EyeshadowBrush;
    public uint ActiveMakeupColorHex { get; set; } = 0xE6B96Bu;
    public float ActiveMakeupBrushRadius { get; set; } = 13f;
    public float ActiveMakeupOpacity { get; set; } = 0.65f;
    public bool MakeupMirrorSymmetry { get; set; } = true;

    // Interactive Batik Canting state
    public uint ActiveBatikColorHex { get; set; } = 0xB87E3Cu;
    public float ActiveBatikBrushRadius { get; set; } = 7f;
    public BatikSymmetryMode ActiveBatikSymmetry { get; set; } = BatikSymmetryMode.KawungFourWay;

    public MakeupCanvasBuffer MakeupBuffer => _makeupBuffer;
    public BatikCanvasBuffer BatikBuffer => _batikBuffer;
    public NailArtCanvasBuffer NailBuffer => _nailBuffer;
    public VfxParticlePool Particles => _particles;
    public AssetCache AssetsCache => _assets;

    public event Action? PaintStrokeCompleted;
    public event Action<int>? NailSelected;

    public void TriggerWardrobeSparkle()
    {
        _dollRenderer.Invalidate();
        _particles.EmitBurst(
            new Vector2(StageWidth * 0.5f, StageHeight * 0.48f),
            VfxKind.SparkleStar, 26, 0xF5CE62u, 0xF7A8C8u, speed: 120f);
    }

    public void TriggerSkinPrepBubbles()
    {
        _particles.EmitBurst(
            new Vector2(StageWidth * 0.5f, StageHeight * 0.48f),
            VfxKind.SoapBubble, 28, 0xFFFDFCu, 0xFAD8EAu, speed: 90f);
    }

    public void TriggerRunwayEntrance()
    {
        _runwayProgress = 0f;
        _particles.EmitBurst(new Vector2(StageWidth * 0.5f, StageHeight * 0.45f), VfxKind.SparkleStar, 32, 0xFFE59Cu, 0xF48FB1u, 130f);
    }

    public void TriggerCelebrationConfetti()
    {
        _particles.EmitConfettiRain(StageWidth, 80);
        _particles.EmitBurst(new Vector2(StageWidth * 0.5f, StageHeight * 0.36f), VfxKind.HeartBubble, 18, 0xF48FB1u, 0xF5CE62u, 115f);
    }

    public void TriggerCameraFlash()
    {
        _flashAlpha = 1f;
        _particles.EmitBurst(new Vector2(StageWidth * 0.5f, StageHeight * 0.42f), VfxKind.SparkleStar, 30, 0xFFFFFFu, 0xF5CE62u, 140f);
    }

    public void InvalidateDoll() => _dollRenderer.Invalidate();

    protected override void Update(in GameTime time)
    {
        float dt = MathF.Min(0.05f, time.Delta);
        _stageTime += dt;
        _creditsScrollX += dt * 78f;

        if (_flashAlpha > 0f)
            _flashAlpha = MathF.Max(0f, _flashAlpha - dt * 2.4f);

        if (Mode == StageMode.RunwayShow && _runwayProgress < 1f)
            _runwayProgress = MathF.Min(1f, _runwayProgress + dt * 0.62f);

        string? auraKey = NusantaraCatalog.FindItem(Profile.ActiveLook.AuraEffectId)?.SilhouetteKey;
        if (Mode == StageMode.HomeShowcase || Mode == StageMode.CreditsStage)
            auraKey ??= "melati";

        _particles.Update(dt, StageWidth, StageHeight, auraKey);
        HandleCanvasInput();
    }

    private void HandleCanvasInput()
    {
        var mouse = Input.MousePosition;

        if (Mode == StageMode.MakeupStudio)
        {
            var faceTarget = GetMakeupFaceTargetRect();
            if (Input.IsPressed(MouseButton.Left) && faceTarget.Contains(mouse))
            {
                _makeupBuffer.BeginStrokeSnapshot();
                _isPainting = true;
                var local = MapToBuffer(mouse, faceTarget, MakeupCanvasBuffer.Size);
                _lastPaintCanvasPos = local;
                _makeupBuffer.PaintSegment(local.X, local.Y, local.X, local.Y,
                    ActiveMakeupTool, ActiveMakeupColorHex, ActiveMakeupBrushRadius, ActiveMakeupOpacity, MakeupMirrorSymmetry);
                Profile.ActiveMakeup.CustomBrushStrokeCount = _makeupBuffer.StrokeCount;
                EmitBrushSparkle(mouse);
            }
            else if (_isPainting && Input.IsDown(MouseButton.Left))
            {
                var local = MapToBuffer(mouse, faceTarget, MakeupCanvasBuffer.Size);
                _makeupBuffer.PaintSegment(_lastPaintCanvasPos.X, _lastPaintCanvasPos.Y, local.X, local.Y,
                    ActiveMakeupTool, ActiveMakeupColorHex, ActiveMakeupBrushRadius, ActiveMakeupOpacity, MakeupMirrorSymmetry);
                _lastPaintCanvasPos = local;
                Profile.ActiveMakeup.CustomBrushStrokeCount = _makeupBuffer.StrokeCount;
                if (FrameCount % 3 == 0) EmitBrushSparkle(mouse);
            }
            else if (_isPainting && !Input.IsDown(MouseButton.Left))
            {
                _isPainting = false;
                PaintStrokeCompleted?.Invoke();
            }
        }
        else if (Mode == StageMode.BatikStudio)
        {
            var batikRect = GetBatikCanvasRect();
            if (Input.IsPressed(MouseButton.Left) && batikRect.Contains(mouse))
            {
                _isPainting = true;
                var local = MapToBuffer(mouse, batikRect, BatikCanvasBuffer.Size);
                _lastPaintCanvasPos = local;
                _batikBuffer.PaintCantingStroke(local.X, local.Y, local.X, local.Y,
                    ActiveBatikColorHex, ActiveBatikBrushRadius, ActiveBatikSymmetry);
                EmitBrushSparkle(mouse);
            }
            else if (_isPainting && Input.IsDown(MouseButton.Left))
            {
                var local = MapToBuffer(mouse, batikRect, BatikCanvasBuffer.Size);
                _batikBuffer.PaintCantingStroke(_lastPaintCanvasPos.X, _lastPaintCanvasPos.Y, local.X, local.Y,
                    ActiveBatikColorHex, ActiveBatikBrushRadius, ActiveBatikSymmetry);
                _lastPaintCanvasPos = local;
                if (FrameCount % 4 == 0) EmitBrushSparkle(mouse);
            }
            else if (_isPainting && !Input.IsDown(MouseButton.Left))
            {
                _isPainting = false;
                _dollRenderer.Invalidate();
                PaintStrokeCompleted?.Invoke();
            }
        }
        else if (Mode == StageMode.NailSalon)
        {
            if (Input.IsPressed(MouseButton.Left))
            {
                int hit = _nailBuffer.HitTestNail(mouse.X, mouse.Y, StageWidth, StageHeight);
                if (hit >= 0)
                {
                    _nailBuffer.SelectedNailIndex = hit;
                    _particles.EmitBurst(mouse, VfxKind.SparkleStar, 14, _nailBuffer.Nails[hit].BaseHex, 0xF5CE62u, 85f);
                    NailSelected?.Invoke(hit);
                }
            }
        }
        else
        {
            _isPainting = false;
        }
    }

    private void EmitBrushSparkle(Vector2 pos)
    {
        var kind = ActiveMakeupTool == MakeupToolType.FaceWashBubble ? VfxKind.SoapBubble : VfxKind.SparkleStar;
        _particles.EmitBurst(pos, kind, 3, ActiveMakeupColorHex, 0xFFFDF5u, 45f);
    }

    protected override void Draw(in GameTime time)
    {
        Framebuffer.Clear(ColorUtil.FromRgb(0xFFF6F2u));
        Batch.Begin(Framebuffer);

        switch (Mode)
        {
            case StageMode.HomeShowcase:
                DrawHomeShowcase();
                break;
            case StageMode.CharacterStudio:
            case StageMode.DressUpStudio:
                DrawAtelierStage();
                break;
            case StageMode.MakeupStudio:
                DrawMakeupCloseUpStage();
                break;
            case StageMode.BatikStudio:
                DrawBatikCantingStage();
                break;
            case StageMode.RunwayShow:
                DrawRunwayShowStage();
                break;
            case StageMode.PhotoMagazine:
                DrawPhotoMagazineStage();
                break;
            case StageMode.NailSalon:
                DrawNailSalonStage();
                break;
            case StageMode.CreditsStage:
                DrawCreditsStage();
                break;
        }

        // Ambient & burst VFX particles on every stage
        _particles.Draw(Batch, _stageTime);

        // Camera flash burst overlay
        if (_flashAlpha > 0.01f)
            Batch.FillRect(new Rect(0, 0, StageWidth, StageHeight), ColorUtil.FromRgb(0xFFFDF8u, (byte)(_flashAlpha * 235)));

        // Signature side-scrolling credit ribbon on the dedicated Credits Stage (Avalonia bottom bar scrolls globally!)
        if (Mode == StageMode.CreditsStage)
            DrawSideScrollingCreditsRibbon(StageHeight - 50f, prominent: true);

        Batch.End();
    }

    // ------------------------------------------------------------------ Stage Renderers

    private void DrawHomeShowcase()
    {
        DrawBackdrop("hero-boutique.png", overlayHex: 0xFFF6F2u, overlayAlpha: 52);

        // Soft warm vignette floor platform
        Batch.FillRect(new Rect(0, StageHeight - 130, StageWidth, 130), ColorUtil.FromRgb(0x3B2336u, 65));

        // All 3 animated sprite-gen Nusantara dolls breathing in harmony!
        int frame = (int)(_stageTime * 7.5f) % 8;
        DrawAnimatedStripDoll("zahra", frame, new Vector2(182f, StageHeight - 28f), 0.94f, bobPhase: 1.4f);
        DrawAnimatedStripDoll("kirana", frame, new Vector2(658f, StageHeight - 28f), 0.94f, bobPhase: 2.7f);
        DrawAnimatedStripDoll("ayu", frame, new Vector2(420f, StageHeight - 18f), 1.12f, bobPhase: 0.0f);

        // Luminous floating golden halo behind Ayu
        float glow = 0.7f + 0.3f * MathF.Sin(_stageTime * 2.2f);
        Batch.DrawCircle(new Vector2(420f, 345f), 215f + glow * 8f, ColorUtil.FromRgb(0xF5D27Au, 95), 2.5f);
    }

    private void DrawAtelierStage()
    {
        var bd = NusantaraCatalog.FindBackdrop(ActiveBackdropId);
        DrawBackdrop(bd.AssetFileName, overlayHex: 0xFFF8F4u, overlayAlpha: 128);

        // Elegant pastel boutique arch pedestal framing the customizable doll
        var cx = StageWidth * 0.5f;
        Batch.FillCircle(new Vector2(cx, 315f), 245f, ColorUtil.FromRgb(0xFFFDFCu, 120));
        Batch.DrawCircle(new Vector2(cx, 315f), 248f, ColorUtil.FromRgb(0xE6B95Cu, 155), 3f);
        Batch.DrawCircle(new Vector2(cx, 315f), 238f, ColorUtil.FromRgb(0xF49AB8u, 110), 1.5f);

        // Interactive customizable Blitz.Net fashion doll
        _dollRenderer.DrawDoll(
            Batch, Profile.ActiveCharacter, Profile.ActiveLook, Profile.ActiveMakeup,
            _makeupBuffer, _batikBuffer, new Vector2(cx, StageHeight - 36f), scale: 1.06f, _stageTime);

        // Subtle character nameplate badge in top-left corner
        Batch.FillRect(new Rect(20, 18, 250, 44), ColorUtil.FromRgb(0xFFFDFBu, 215));
        Batch.DrawRect(new Rect(20, 18, 250, 44), ColorUtil.FromRgb(0xE6B95Cu, 180), 1.5f);
        Batch.DrawString($"{Profile.ActiveCharacter.DisplayName}  *  {Profile.ActiveCharacter.RegionName}", new Vector2(34, 34), ColorUtil.FromRgb(0x3B2336u), 1.35f);
    }

    private void DrawMakeupCloseUpStage()
    {
        DrawBackdrop("hero-boutique.png", overlayHex: 0xFFF5F8u, overlayAlpha: 185);

        // Illuminated vanity mirror circle around face!
        var center = new Vector2(StageWidth * 0.5f, StageHeight * 0.50f);
        Batch.FillCircle(center, 278f, ColorUtil.FromRgb(0xFFFDFCu, 220));
        Batch.DrawCircle(center, 282f, ColorUtil.FromRgb(0xE6B95Cu, 200), 4f);

        // Warm vanity mirror bulbs around perimeter
        for (int i = 0; i < 16; i++)
        {
            float ang = i * (MathF.PI * 2f / 16f) + _stageTime * 0.08f;
            var bp = center + new Vector2(MathF.Cos(ang) * 296f, MathF.Sin(ang) * 296f);
            float pulse = 0.75f + 0.25f * MathF.Sin(_stageTime * 3.5f + i);
            Batch.FillCircle(bp, 9f, ColorUtil.FromRgb(0xFFE7A8u, (byte)(pulse * 120)));
            Batch.FillCircle(bp, 4.5f, ColorUtil.FromRgb(0xFFFDF4u, 240));
        }

        // Draw doll zoomed-in cleanly onto the face!
        // Face center in doll coords is (180, 128); at scale 2.75 -> doll bottom sits cleanly below viewport.
        const float zoom = 2.75f;
        float dollBottomY = center.Y + (FashionDollRenderer.DollHeight - 128f) * zoom;
        _dollRenderer.DrawDoll(
            Batch, Profile.ActiveCharacter, Profile.ActiveLook, Profile.ActiveMakeup,
            _makeupBuffer, _batikBuffer, new Vector2(center.X, dollBottomY), scale: zoom, _stageTime, faceCloseUp: true);

        // Live brush preview ring at cursor
        var mouse = Input.MousePosition;
        var faceTarget = GetMakeupFaceTargetRect();
        if (faceTarget.Contains(mouse))
        {
            float displayR = ActiveMakeupBrushRadius * (faceTarget.Width / MakeupCanvasBuffer.Size);
            Batch.DrawCircle(mouse, displayR, ColorUtil.FromRgb(ActiveMakeupColorHex, 235), 2f);
            Batch.DrawCircle(mouse, displayR + 2f, ColorUtil.FromRgb(0xFFFFFFu, 200), 1.2f);
            if (MakeupMirrorSymmetry)
            {
                float mirrorX = faceTarget.X + faceTarget.Width - (mouse.X - faceTarget.X);
                Batch.DrawCircle(new Vector2(mirrorX, mouse.Y), displayR, ColorUtil.FromRgb(ActiveMakeupColorHex, 130), 1.5f);
            }
        }

        // Top hint is rendered cleanly by Avalonia's crisp stage caption pill (no overlap!)
    }

    private void DrawBatikCantingStage()
    {
        DrawBackdrop("bg-borobudur.png", overlayHex: 0xFFF8F2u, overlayAlpha: 175);

        var rect = GetBatikCanvasRect();
        // Double-Bezel wooden Batik embroidery frame
        Batch.FillRect(new Rect(rect.X - 18, rect.Y - 18, rect.Width + 36, rect.Height + 36), ColorUtil.FromRgb(0xC9985Au, 235));
        Batch.FillRect(new Rect(rect.X - 10, rect.Y - 10, rect.Width + 20, rect.Height + 20), ColorUtil.FromRgb(0xFFFDF8u, 250));

        // Live Batik texture
        Batch.Draw(new TextureRegion(_batikBuffer.Texture), rect, Color.White);
        Batch.DrawRect(rect, ColorUtil.FromRgb(0x9C6E34u, 210), 2f);

        // Subtle golden symmetry guides
        if (ActiveBatikSymmetry is BatikSymmetryMode.MirrorHorizontal or BatikSymmetryMode.KawungFourWay)
            Batch.DrawLine(new Vector2(rect.X + rect.Width * 0.5f, rect.Y), new Vector2(rect.X + rect.Width * 0.5f, rect.Y + rect.Height), ColorUtil.FromRgb(0xE6B95Cu, 110), 1.5f);
        if (ActiveBatikSymmetry == BatikSymmetryMode.KawungFourWay)
            Batch.DrawLine(new Vector2(rect.X, rect.Y + rect.Height * 0.5f), new Vector2(rect.X + rect.Width, rect.Y + rect.Height * 0.5f), ColorUtil.FromRgb(0xE6B95Cu, 110), 1.5f);

        // Right-side live miniature fashion doll preview wearing the Batik live!
        var previewBox = new Rect(535, 92, 272, 515);
        Batch.FillRect(previewBox, ColorUtil.FromRgb(0xFFFDFCu, 228));
        Batch.DrawRect(previewBox, ColorUtil.FromRgb(0xE6B95Cu, 185), 2f);
        var previewLook = Profile.ActiveLook.Clone();
        previewLook.UseCustomBatikOnGarment = true;
        _dollRenderer.DrawDoll(
            Batch, Profile.ActiveCharacter, previewLook, Profile.ActiveMakeup,
            _makeupBuffer, _batikBuffer, new Vector2(previewBox.X + previewBox.Width * 0.5f, previewBox.Y + previewBox.Height - 22f),
            scale: 0.85f, _stageTime);

        string previewTitle = IsIndonesian ? "PRATINJAU BUSANA LIVE" : "LIVE GARMENT PREVIEW";
        Batch.DrawString(previewTitle, new Vector2(previewBox.X + 42, previewBox.Y + 14), ColorUtil.FromRgb(0x4A2B40u), 1.2f);

        // Canting cursor ring
        var mouse = Input.MousePosition;
        if (rect.Contains(mouse))
        {
            float dr = ActiveBatikBrushRadius * (rect.Width / BatikCanvasBuffer.Size);
            Batch.DrawCircle(mouse, dr, ColorUtil.FromRgb(ActiveBatikColorHex, 240), 2f);
        }
    }

    private void DrawRunwayShowStage()
    {
        DrawBackdrop("bg-runway-palace.png", overlayHex: 0x3A1E34u, overlayAlpha: 38);

        // Sweeping luminous pastel spotlights
        float beam1X = StageWidth * 0.5f + MathF.Sin(_stageTime * 1.4f) * 210f;
        float beam2X = StageWidth * 0.5f + MathF.Cos(_stageTime * 1.15f) * 210f;
        Batch.FillTriangle(new Vector2(220, 0), new Vector2(beam1X - 95, StageHeight), new Vector2(beam1X + 95, StageHeight), ColorUtil.FromRgb(0xFAD0E6u, 45));
        Batch.FillTriangle(new Vector2(740, 0), new Vector2(beam2X - 95, StageHeight), new Vector2(beam2X + 95, StageHeight), ColorUtil.FromRgb(0xFFE7A8u, 45));

        // Model gracefully glides forward down the illuminated catwalk (ease-out cubic)
        float eased = 1f - MathF.Pow(1f - _runwayProgress, 3f);
        float scale = 0.58f + eased * 0.52f;
        float footY = 445f + eased * 165f;
        float strutX = StageWidth * 0.5f + (1f - eased) * MathF.Sin(_stageTime * 8f) * 14f;

        // Glowing golden spotlight pool at model's feet
        Batch.FillCircle(new Vector2(strutX, footY - 8f), 84f * scale, ColorUtil.FromRgb(0xFFE7A8u, 72));

        _dollRenderer.DrawDoll(
            Batch, Profile.ActiveCharacter, Profile.ActiveLook, Profile.ActiveMakeup,
            _makeupBuffer, _batikBuffer, new Vector2(strutX, footY), scale, _stageTime);
    }

    private void DrawPhotoMagazineStage()
    {
        var bd = NusantaraCatalog.FindBackdrop(ActiveBackdropId);
        uint tint = Lighting switch
        {
            LightingPreset.GoldenSunrise => 0xFFE3B8u,
            LightingPreset.SakuraDream => 0xFBD2E6u,
            LightingPreset.RoyalSpotlight => 0xE7D4F5u,
            _ => 0xFFFDF8u
        };
        byte tintAlpha = Lighting == LightingPreset.SoftAtelier ? (byte)28 : (byte)64;
        DrawBackdrop(bd.AssetFileName, overlayHex: tint, overlayAlpha: tintAlpha);

        // Either player's custom dressed doll OR animated sprite-gen collector doll!
        if (ShowCollectorDollInPhoto)
        {
            int frame = (int)(_stageTime * 7.5f) % 8;
            DrawAnimatedStripDoll(CollectorDollId, frame, new Vector2(StageWidth * 0.5f, StageHeight - 24f), 1.12f, 0f);
        }
        else
        {
            _dollRenderer.DrawDoll(
                Batch, Profile.ActiveCharacter, Profile.ActiveLook, Profile.ActiveMakeup,
                _makeupBuffer, _batikBuffer, new Vector2(StageWidth * 0.5f, StageHeight - 24f), scale: 1.08f, _stageTime);
        }

        if (MagazineFrameEnabled)
        {
            // Editorial Vogue/Nusantara Magazine Cover Masthead & Gold Double Border (zero text overlap!)
            Batch.DrawRect(new Rect(22, 18, StageWidth - 44, StageHeight - 36), ColorUtil.FromRgb(0xE6B95Cu, 230), 3f);
            Batch.DrawRect(new Rect(30, 26, StageWidth - 60, StageHeight - 52), ColorUtil.FromRgb(0xFFFDF8u, 190), 1.5f);

            // Top translucent editorial masthead
            Batch.FillRect(new Rect(32, 28, StageWidth - 64, 96), ColorUtil.FromRgb(0x2C1B2Eu, 152));
            Batch.DrawString("INDONESIAN BEAUTY", new Vector2(182, 42), ColorUtil.FromRgb(0xFFFDF8u), 3.4f);
            Batch.DrawString("M A G A Z I N E   *   E D I S I   N U S A N T A R A", new Vector2(204, 94), ColorUtil.FromRgb(0xF6D482u), 1.25f);

            // Bottom editorial cover story strip
            Batch.FillRect(new Rect(32, StageHeight - 96, StageWidth - 64, 66), ColorUtil.FromRgb(0x2C1B2Eu, 162));
            Batch.DrawString(MagazineHeadline.ToUpperInvariant(), new Vector2(52, StageHeight - 84), ColorUtil.FromRgb(0xFFFDF8u), 2.0f);
            Batch.DrawString(MagazineSubline.ToUpperInvariant(), new Vector2(52, StageHeight - 52), ColorUtil.FromRgb(0xF8C6D8u), 1.2f);
        }
    }

    private void DrawNailSalonStage()
    {
        DrawBackdrop("hero-boutique.png", overlayHex: 0xFFF6F9u, overlayAlpha: 195);
        var skin = NusantaraCatalog.FindSkinTone(Profile.ActiveCharacter.SkinToneId);
        _nailBuffer.Draw(Batch, StageWidth, StageHeight, skin.BaseHex, skin.ShadowHex, _stageTime);

        // Top hint is rendered cleanly by Avalonia's crisp stage caption pill!
    }

    private void DrawCreditsStage()
    {
        DrawBackdrop("bg-monas-jakarta.png", overlayHex: 0x2A182Cu, overlayAlpha: 108);

        // Top editorial tribute card with Syubadubin emblem (cleanly above the 3 dolls — zero overlap!)
        Batch.FillRect(new Rect(112, 34, 616, 134), ColorUtil.FromRgb(0xFFFDF9u, 232));
        Batch.DrawRect(new Rect(112, 34, 616, 134), ColorUtil.FromRgb(0xE6B95Cu, 235), 2.5f);

        var emblem = _assets.GetArt("app-emblem.png");
        if (emblem is not null)
        {
            float pulse = 1f + MathF.Sin(_stageTime * 2.2f) * 0.03f;
            float sz = 104f * pulse;
            Batch.Draw(new TextureRegion(emblem), new Rect(132, 49 + (104f - sz) * 0.5f, sz, sz), Color.White);
        }

        Batch.DrawString("INDONESIAN BEAUTY", new Vector2(258, 56), ColorUtil.FromRgb(0xB83C6Au), 2.5f);
        Batch.DrawString("DIBUAT OLEH ARIANA MISCHA FADHILA", new Vector2(258, 98), ColorUtil.FromRgb(0x2C1E2Fu), 1.55f);
        Batch.DrawString("DARI SYUBADUBIN STUDIOS", new Vector2(258, 128), ColorUtil.FromRgb(0xB88232u), 1.45f);

        // Animated sprite-gen Nusantara companions celebrating gracefully below the banner!
        int frame = (int)(_stageTime * 7.5f) % 8;
        DrawAnimatedStripDoll("ayu", frame, new Vector2(180f, StageHeight - 62f), 0.90f, 0f);
        DrawAnimatedStripDoll("zahra", frame, new Vector2(420f, StageHeight - 62f), 0.90f, 1.5f);
        DrawAnimatedStripDoll("kirana", frame, new Vector2(660f, StageHeight - 62f), 0.90f, 3.0f);
    }

    private void DrawSideScrollingCreditsRibbon(float y, bool prominent)
    {
        float h = prominent ? 44f : 30f;
        Batch.FillRect(new Rect(0, y, StageWidth, h), ColorUtil.FromRgb(0x2B192Du, prominent ? (byte)220 : (byte)185));
        Batch.DrawLine(new Vector2(0, y), new Vector2(StageWidth, y), ColorUtil.FromRgb(0xE6B95Cu, 225), 2f);

        string msg = IsIndonesian
            ? "  *  DIBUAT OLEH ARIANA MISCHA FADHILA DARI SYUBADUBIN STUDIOS  *  INDONESIAN BEAUTY: CANTIK DENGAN GAYAMU, BERSINAR DENGAN KREATIVITASMU  *  .NET 10 + AVALONIA UI + BLITZ.NET  *  "
            : "  *  CREATED BY ARIANA MISCHA FADHILA FROM SYUBADUBIN STUDIOS  *  INDONESIAN BEAUTY: DRESS YOUR DREAMS, SHINE YOUR STYLE!  *  .NET 10 + AVALONIA UI + BLITZ.NET  *  ";

        float scale = prominent ? 1.55f : 1.25f;
        float textWidth = msg.Length * 8f * scale;
        float offset = _creditsScrollX % textWidth;
        float textY = y + (h - 10f * scale) * 0.5f;

        Batch.DrawString(msg, new Vector2(StageWidth - offset, textY), ColorUtil.FromRgb(0xFFE7A8u), scale);
        Batch.DrawString(msg, new Vector2(StageWidth - offset + textWidth, textY), ColorUtil.FromRgb(0xFFE7A8u), scale);
        if (StageWidth - offset > 0)
            Batch.DrawString(msg, new Vector2(StageWidth - offset - textWidth, textY), ColorUtil.FromRgb(0xFFE7A8u), scale);
    }

    private void DrawAnimatedStripDoll(string characterId, int frameIndex, Vector2 centerBottom, float scale, float bobPhase)
    {
        var strip = _assets.GetCharacterStrip(characterId);
        if (strip is null) return;

        float bob = MathF.Sin(_stageTime * 2.1f + bobPhase) * 3.5f;
        float w = strip.FrameWidth * scale;
        float h = strip.FrameHeight * scale;
        var dest = new Rect(centerBottom.X - w * 0.5f, centerBottom.Y - h - bob, w, h);

        Batch.FillCircle(new Vector2(centerBottom.X, centerBottom.Y - 6f), 54f * scale, ColorUtil.FromRgb(0x2B192Du, 52));
        Batch.Draw(strip.GetFrame(frameIndex), dest, Color.White);
    }

    private void DrawBackdrop(string assetFileName, uint overlayHex, byte overlayAlpha)
    {
        var tex = _assets.GetArt(assetFileName);
        if (tex is not null)
        {
            Batch.Draw(new TextureRegion(tex), new Rect(0, 0, StageWidth, StageHeight), Color.White);
        }
        else
        {
            Batch.FillRect(new Rect(0, 0, StageWidth, StageHeight), ColorUtil.FromRgb(0xFFF3ECu));
        }

        if (overlayAlpha > 0)
            Batch.FillRect(new Rect(0, 0, StageWidth, StageHeight), ColorUtil.FromRgb(overlayHex, overlayAlpha));
    }

    public static Rect GetMakeupFaceTargetRect()
    {
        const float zoom = 2.75f;
        var center = new Vector2(StageWidth * 0.5f, StageHeight * 0.50f);
        float drawW = FashionDollRenderer.DollWidth * zoom;
        float drawH = FashionDollRenderer.DollHeight * zoom;
        float x = center.X - drawW * 0.5f;
        float dollBottomY = center.Y + (FashionDollRenderer.DollHeight - 128f) * zoom;
        float y = dollBottomY - drawH;
        return new Rect(
            x + FashionDollRenderer.FaceMakeupRegion.X * zoom,
            y + FashionDollRenderer.FaceMakeupRegion.Y * zoom,
            FashionDollRenderer.FaceMakeupRegion.Width * zoom,
            FashionDollRenderer.FaceMakeupRegion.Height * zoom);
    }

    public static Rect GetBatikCanvasRect() => new(42, 112, 456, 456);

    private static Vector2 MapToBuffer(Vector2 stagePos, Rect targetRect, int bufferSize)
    {
        float u = (stagePos.X - targetRect.X) / MathF.Max(1f, targetRect.Width);
        float v = (stagePos.Y - targetRect.Y) / MathF.Max(1f, targetRect.Height);
        return new Vector2(Math.Clamp(u, 0f, 1f) * (bufferSize - 1), Math.Clamp(v, 0f, 1f) * (bufferSize - 1));
    }
}
