using System.Buffers.Binary;
using System.Numerics;

namespace GameTest;

/// <summary>The textures the game draws, by XNA asset name, resolved to PNG files. No Yak2D references.</summary>
public static class TextureTable
{
    /// <summary>
    /// The 55 drawn textures (legacy/GravityWell.cs draw code). Bum1–9 are only drawn inside a
    /// commented-out block, so they and the other unused PNGs are not loaded.
    /// </summary>
    public static readonly IReadOnlyList<string> Names = BuildNames();

    private static string[] BuildNames()
    {
        var names = new List<string> { "Ship" };
        for (int i = 1; i <= 6; i++) names.Add($"EngineFire{i}");
        names.Add("Asteroid");
        names.Add("Asteroid2");
        names.Add("Asteroid3");
        for (int i = 1; i <= 27; i++) names.Add($"AstExp{i}");
        for (int i = 0; i <= 6; i++) names.Add($"BlackHole{i}");
        names.Add("MinRock");
        for (int i = 1; i <= 6; i++) names.Add($"Bullet{i}");
        names.Add("BulletEnd1");
        names.Add("BulletEnd2");
        names.Add("Neb");
        names.Add("menu");
        return names.ToArray();
    }

    /// <summary>Name → &lt;texturesDir&gt;/&lt;Name&gt;.png. Throws <see cref="FileNotFoundException"/> naming the first missing file.</summary>
    public static IReadOnlyDictionary<string, string> ResolvePaths(string texturesDir)
    {
        var result = new Dictionary<string, string>(Names.Count);
        foreach (var name in Names)
        {
            var path = Path.GetFullPath(Path.Combine(texturesDir, name + ".png"));
            if (!File.Exists(path))
                throw new FileNotFoundException($"Texture '{name}' not found: {path}", path);
            result[name] = path;
        }
        return result;
    }

    private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    /// <summary>Width and height from the PNG IHDR chunk (big-endian uint32 at bytes 16 and 20).</summary>
    public static Vector2 ReadPngSize(string path)
    {
        Span<byte> header = stackalloc byte[24];
        using (var fs = File.OpenRead(path))
        {
            int read = 0;
            while (read < header.Length)
            {
                int n = fs.Read(header[read..]);
                if (n == 0) throw new InvalidDataException($"PNG too short: {path}");
                read += n;
            }
        }
        if (!header[..8].SequenceEqual(PngSignature))
            throw new InvalidDataException($"Not a PNG file: {path}");
        uint w = BinaryPrimitives.ReadUInt32BigEndian(header.Slice(16, 4));
        uint h = BinaryPrimitives.ReadUInt32BigEndian(header.Slice(20, 4));
        return new Vector2(w, h);
    }
}
