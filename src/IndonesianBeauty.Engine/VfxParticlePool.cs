using System.Numerics;
using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;

namespace IndonesianBeauty.Engine;

public enum VfxKind : byte
{
    MelatiPetal,
    SakuraPetal,
    GoldenFirefly,
    SparkleStar,
    HeartBubble,
    ConfettiRibbon,
    SoapBubble
}

/// <summary>
/// Pre-allocated, zero-GC-per-frame particle pool for smooth 60 FPS pastel VFX in Blitz.Net.
/// </summary>
public sealed class VfxParticlePool
{
    private struct Particle
    {
        public bool Active;
        public VfxKind Kind;
        public Vector2 Position;
        public Vector2 Velocity;
        public float Life;
        public float MaxLife;
        public float Size;
        public float Phase;
        public float Spin;
        public uint ColorHex;
    }

    private readonly Particle[] _pool;
    private readonly Random _rng = new(20261215);
    private float _ambientTimer;

    public VfxParticlePool(int capacity = 260)
    {
        _pool = new Particle[Math.Max(64, capacity)];
    }

    public int ActiveCount { get; private set; }

    public void Clear()
    {
        Array.Clear(_pool, 0, _pool.Length);
        ActiveCount = 0;
    }

    public void EmitBurst(Vector2 origin, VfxKind kind, int count, uint primaryHex, uint secondaryHex, float speed = 95f)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (float)(_rng.NextDouble() * Math.PI * 2.0);
            float mag = speed * (0.35f + (float)_rng.NextDouble() * 0.85f);
            var vel = new Vector2(MathF.Cos(angle) * mag, MathF.Sin(angle) * mag - 24f);
            Spawn(new Particle
            {
                Active = true,
                Kind = kind,
                Position = origin + new Vector2((float)(_rng.NextDouble() - 0.5) * 14f, (float)(_rng.NextDouble() - 0.5) * 14f),
                Velocity = vel,
                Life = 0f,
                MaxLife = 0.7f + (float)_rng.NextDouble() * 0.9f,
                Size = 3.5f + (float)_rng.NextDouble() * 5.0f,
                Phase = (float)(_rng.NextDouble() * Math.PI * 2.0),
                Spin = (float)(_rng.NextDouble() * 5.0 - 2.5),
                ColorHex = (i & 1) == 0 ? primaryHex : secondaryHex
            });
        }
    }

    public void EmitConfettiRain(float width, int count = 56)
    {
        uint[] palette = [0xF48FB1u, 0xF5CE62u, 0xC9B1F8u, 0x9DE0DCu, 0xFFFDF8u, 0xF9B8A0u];
        for (int i = 0; i < count; i++)
        {
            Spawn(new Particle
            {
                Active = true,
                Kind = VfxKind.ConfettiRibbon,
                Position = new Vector2((float)_rng.NextDouble() * width, -10f - (float)_rng.NextDouble() * 140f),
                Velocity = new Vector2((float)(_rng.NextDouble() - 0.5) * 40f, 70f + (float)_rng.NextDouble() * 95f),
                Life = 0f,
                MaxLife = 2.6f + (float)_rng.NextDouble() * 1.8f,
                Size = 4f + (float)_rng.NextDouble() * 4f,
                Phase = (float)(_rng.NextDouble() * Math.PI * 2.0),
                Spin = (float)(_rng.NextDouble() * 6.0 - 3.0),
                ColorHex = palette[i % palette.Length]
            });
        }
    }

    public void Update(float dt, float stageWidth, float stageHeight, string? auraKey)
    {
        _ambientTimer += dt;
        float interval = auraKey switch
        {
            "fireflies" => 0.14f,
            "hearts" => 0.22f,
            "starlight" => 0.11f,
            _ => 0.18f
        };

        while (_ambientTimer >= interval)
        {
            _ambientTimer -= interval;
            SpawnAmbient(stageWidth, stageHeight, auraKey);
        }

        int alive = 0;
        for (int i = 0; i < _pool.Length; i++)
        {
            ref var p = ref _pool[i];
            if (!p.Active) continue;

            p.Life += dt;
            if (p.Life >= p.MaxLife)
            {
                p.Active = false;
                continue;
            }

            p.Phase += dt * (2.0f + MathF.Abs(p.Spin));
            switch (p.Kind)
            {
                case VfxKind.MelatiPetal:
                case VfxKind.SakuraPetal:
                    p.Position.X += (p.Velocity.X + MathF.Sin(p.Phase) * 26f) * dt;
                    p.Position.Y += p.Velocity.Y * dt;
                    break;
                case VfxKind.GoldenFirefly:
                    p.Position.X += (p.Velocity.X + MathF.Sin(p.Phase * 1.4f) * 18f) * dt;
                    p.Position.Y += (p.Velocity.Y + MathF.Cos(p.Phase) * 14f) * dt;
                    break;
                case VfxKind.HeartBubble:
                case VfxKind.SoapBubble:
                    p.Position.X += MathF.Sin(p.Phase * 1.6f) * 16f * dt;
                    p.Position.Y += p.Velocity.Y * dt;
                    break;
                case VfxKind.ConfettiRibbon:
                    p.Velocity.Y += 45f * dt;
                    p.Position.X += (p.Velocity.X + MathF.Sin(p.Phase * 2.2f) * 32f) * dt;
                    p.Position.Y += p.Velocity.Y * dt;
                    break;
                default:
                    p.Velocity *= MathF.Pow(0.28f, dt);
                    p.Position += p.Velocity * dt;
                    break;
            }

            alive++;
        }

        ActiveCount = alive;
    }

    public void Draw(SpriteBatch batch, float time)
    {
        for (int i = 0; i < _pool.Length; i++)
        {
            ref readonly var p = ref _pool[i];
            if (!p.Active) continue;

            float t = p.Life / p.MaxLife;
            float fade = t < 0.15f ? t / 0.15f : (t > 0.72f ? (1f - t) / 0.28f : 1f);
            byte alpha = (byte)Math.Clamp(fade * 235f, 0, 255);
            if (alpha < 6) continue;

            var col = ColorUtil.FromRgb(p.ColorHex, alpha);
            switch (p.Kind)
            {
                case VfxKind.MelatiPetal:
                case VfxKind.SakuraPetal:
                {
                    float w = p.Size * (0.65f + 0.35f * MathF.Abs(MathF.Cos(p.Phase)));
                    float h = p.Size * 0.58f;
                    batch.FillCircle(p.Position, w, col);
                    batch.FillCircle(p.Position + new Vector2(w * 0.45f, -h * 0.35f), h * 0.8f, ColorUtil.FromRgb(ColorUtil.Lighten(p.ColorHex, 0.35f), (byte)(alpha * 0.85f)));
                    break;
                }
                case VfxKind.GoldenFirefly:
                {
                    float pulse = 0.65f + 0.35f * MathF.Sin(time * 6f + p.Phase);
                    batch.FillCircle(p.Position, p.Size * 1.9f * pulse, ColorUtil.FromRgb(p.ColorHex, (byte)(alpha * 0.26f)));
                    batch.FillCircle(p.Position, p.Size * 0.85f * pulse, ColorUtil.FromRgb(0xFFFDF2u, alpha));
                    break;
                }
                case VfxKind.SparkleStar:
                {
                    float r = p.Size * (1.1f - t * 0.45f);
                    batch.DrawLine(p.Position - new Vector2(r, 0), p.Position + new Vector2(r, 0), col, 1.8f);
                    batch.DrawLine(p.Position - new Vector2(0, r), p.Position + new Vector2(0, r), col, 1.8f);
                    batch.FillCircle(p.Position, r * 0.32f, ColorUtil.FromRgb(0xFFFFFFu, alpha));
                    break;
                }
                case VfxKind.HeartBubble:
                {
                    float r = p.Size * 0.65f;
                    batch.FillCircle(p.Position + new Vector2(-r * 0.55f, -r * 0.25f), r, col);
                    batch.FillCircle(p.Position + new Vector2(r * 0.55f, -r * 0.25f), r, col);
                    batch.FillTriangle(
                        p.Position + new Vector2(-r * 1.35f, 0),
                        p.Position + new Vector2(r * 1.35f, 0),
                        p.Position + new Vector2(0, r * 1.65f),
                        col);
                    break;
                }
                case VfxKind.SoapBubble:
                {
                    batch.FillCircle(p.Position, p.Size, ColorUtil.FromRgb(0xE8F8FFu, (byte)(alpha * 0.30f)));
                    batch.DrawCircle(p.Position, p.Size, ColorUtil.FromRgb(0xFFFFFFu, (byte)(alpha * 0.82f)), 1.2f);
                    batch.FillCircle(p.Position + new Vector2(-p.Size * 0.3f, -p.Size * 0.3f), p.Size * 0.22f, ColorUtil.FromRgb(0xFFFFFFu, alpha));
                    break;
                }
                case VfxKind.ConfettiRibbon:
                {
                    float sx = p.Size * (0.4f + 0.6f * MathF.Abs(MathF.Sin(p.Phase)));
                    float sy = p.Size * 1.3f;
                    batch.FillRect(new Rect(p.Position.X - sx * 0.5f, p.Position.Y - sy * 0.5f, sx, sy), col);
                    break;
                }
            }
        }
    }

    private void SpawnAmbient(float w, float h, string? auraKey)
    {
        switch (auraKey)
        {
            case "sakura":
                Spawn(new Particle
                {
                    Active = true,
                    Kind = VfxKind.SakuraPetal,
                    Position = new Vector2((float)_rng.NextDouble() * w, -10f),
                    Velocity = new Vector2(10f + (float)_rng.NextDouble() * 16f, 26f + (float)_rng.NextDouble() * 24f),
                    MaxLife = 5.5f + (float)_rng.NextDouble() * 3.0f,
                    Size = 4f + (float)_rng.NextDouble() * 3.5f,
                    Phase = (float)(_rng.NextDouble() * 6.28),
                    Spin = 1.1f,
                    ColorHex = _rng.Next(2) == 0 ? 0xFAD0E0u : 0xF5A4C2u
                });
                break;

            case "fireflies":
                Spawn(new Particle
                {
                    Active = true,
                    Kind = VfxKind.GoldenFirefly,
                    Position = new Vector2((float)_rng.NextDouble() * w, h * (0.25f + (float)_rng.NextDouble() * 0.72f)),
                    Velocity = new Vector2((float)(_rng.NextDouble() - 0.5) * 16f, -12f - (float)_rng.NextDouble() * 18f),
                    MaxLife = 3.2f + (float)_rng.NextDouble() * 2.4f,
                    Size = 3.2f + (float)_rng.NextDouble() * 2.8f,
                    Phase = (float)(_rng.NextDouble() * 6.28),
                    Spin = 1.6f,
                    ColorHex = _rng.Next(2) == 0 ? 0xF7CF68u : 0xFFE8A8u
                });
                break;

            case "hearts":
                Spawn(new Particle
                {
                    Active = true,
                    Kind = VfxKind.HeartBubble,
                    Position = new Vector2(w * (0.15f + (float)_rng.NextDouble() * 0.7f), h + 8f),
                    Velocity = new Vector2(0f, -34f - (float)_rng.NextDouble() * 26f),
                    MaxLife = 4.2f + (float)_rng.NextDouble() * 2.2f,
                    Size = 5f + (float)_rng.NextDouble() * 3.5f,
                    Phase = (float)(_rng.NextDouble() * 6.28),
                    Spin = 1.2f,
                    ColorHex = _rng.Next(2) == 0 ? 0xF48FB1u : 0xD2B4F8u
                });
                break;

            case "starlight":
                Spawn(new Particle
                {
                    Active = true,
                    Kind = VfxKind.SparkleStar,
                    Position = new Vector2((float)_rng.NextDouble() * w, (float)_rng.NextDouble() * h),
                    Velocity = new Vector2(0f, -12f),
                    MaxLife = 1.4f + (float)_rng.NextDouble() * 1.2f,
                    Size = 5f + (float)_rng.NextDouble() * 5f,
                    Phase = (float)(_rng.NextDouble() * 6.28),
                    Spin = 2.0f,
                    ColorHex = _rng.Next(2) == 0 ? 0xFFE59Cu : 0xFAD2E8u
                });
                break;

            default:
                Spawn(new Particle
                {
                    Active = true,
                    Kind = VfxKind.MelatiPetal,
                    Position = new Vector2((float)_rng.NextDouble() * w, -10f),
                    Velocity = new Vector2(8f + (float)_rng.NextDouble() * 12f, 24f + (float)_rng.NextDouble() * 22f),
                    MaxLife = 5.5f + (float)_rng.NextDouble() * 3.2f,
                    Size = 4f + (float)_rng.NextDouble() * 3.2f,
                    Phase = (float)(_rng.NextDouble() * 6.28),
                    Spin = 1.0f,
                    ColorHex = _rng.Next(3) == 0 ? 0xF8DF9Au : 0xFFFDF8u
                });
                break;
        }
    }

    private void Spawn(in Particle p)
    {
        for (int i = 0; i < _pool.Length; i++)
        {
            if (!_pool[i].Active)
            {
                _pool[i] = p;
                return;
            }
        }
        // Recycle slot 0 if saturated to keep allocation-free bound.
        _pool[0] = p;
    }
}
