using Blitz.Net.Graphics;
using Blitz.Net.Mathematics;

namespace IndonesianBeauty.Engine;

public sealed record SpriteStripAsset(Texture2D Sheet, int FrameWidth, int FrameHeight, int FrameCount)
{
    public TextureRegion GetFrame(int index)
    {
        int i = ((index % FrameCount) + FrameCount) % FrameCount;
        return new TextureRegion(Sheet, new RectI(i * FrameWidth, 0, FrameWidth, FrameHeight));
    }
}

/// <summary>
/// Cross-platform lazy texture cache backed by Blitz.Net's dependency-free PngCodec.
/// Supports embedded resource stream loading (Avalonia avares:// on Android &amp; Desktop single-file)
/// with automatic filesystem fallback for headless tests.
/// </summary>
public sealed class AssetCache : IDisposable
{
    private readonly string _assetsRoot;
    private readonly Func<string, Stream?>? _streamResolver;
    private readonly Dictionary<string, Texture2D> _textures = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, SpriteStripAsset> _strips = new(StringComparer.OrdinalIgnoreCase);

    public AssetCache(string? assetsRoot = null, Func<string, Stream?>? streamResolver = null)
    {
        _assetsRoot = ResolveAssetsRoot(assetsRoot);
        _streamResolver = streamResolver;
    }

    public string AssetsRoot => _assetsRoot;

    public Texture2D? GetArt(string fileName)
    {
        if (_textures.TryGetValue(fileName, out var cached))
            return cached;

        try
        {
            using var stream = OpenAssetStream($"Art/{fileName}");
            if (stream is null) return null;

            var tex = PngCodec.Decode(stream);
            tex.Name = fileName;
            _textures[fileName] = tex;
            return tex;
        }
        catch
        {
            return null;
        }
    }

    public SpriteStripAsset? GetCharacterStrip(string characterId)
    {
        string key = characterId.ToLowerInvariant();
        if (_strips.TryGetValue(key, out var cached))
            return cached;

        try
        {
            using var stream = OpenAssetStream($"Sprites/{key}-idle-strip.png");
            if (stream is null) return null;

            var sheet = PngCodec.Decode(stream);
            sheet.Name = $"{key}-idle-strip";
            int frames = Math.Max(1, sheet.Width / 320);
            var strip = new SpriteStripAsset(sheet, sheet.Width / frames, sheet.Height, frames);
            _strips[key] = strip;
            return strip;
        }
        catch
        {
            return null;
        }
    }

    private Stream? OpenAssetStream(string relativePath)
    {
        if (_streamResolver is not null)
        {
            var s = _streamResolver(relativePath);
            if (s is not null) return s;
        }

        string diskPath = Path.Combine(_assetsRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
        return File.Exists(diskPath) ? File.OpenRead(diskPath) : null;
    }

    private static string ResolveAssetsRoot(string? explicitRoot)
    {
        if (!string.IsNullOrWhiteSpace(explicitRoot) && Directory.Exists(explicitRoot))
            return explicitRoot;

        string baseDir = AppContext.BaseDirectory;
        string[] candidates =
        [
            Path.Combine(baseDir, "Assets"),
            Path.Combine(Directory.GetCurrentDirectory(), "Assets"),
            Path.Combine(Directory.GetCurrentDirectory(), "src", "IndonesianBeauty.UI", "Assets"),
            Path.Combine(Directory.GetCurrentDirectory(), "src", "IndonesianBeauty.App", "Assets")
        ];

        foreach (string c in candidates)
            if (Directory.Exists(c))
                return c;

        return Path.Combine(baseDir, "Assets");
    }

    public void Dispose()
    {
        _textures.Clear();
        _strips.Clear();
    }
}
