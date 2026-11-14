namespace GameTest;

/// <summary>Where <c>--capture</c> frames go: &lt;dir&gt;/frame_&lt;step:D6&gt;.png. Runtime output only, never committed.</summary>
public static class CaptureFiles
{
    public static string PathFor(string dir, int step) => Path.Combine(dir, $"frame_{step:D6}.png");

    /// <summary>Encodes top-down RGBA bytes and writes them; returns the file path.</summary>
    public static string Write(string dir, int step, int width, int height, ReadOnlySpan<byte> rgba)
    {
        var path = PathFor(dir, step);
        File.WriteAllBytes(path, PngEncoder.Encode(width, height, rgba));
        return path;
    }
}
