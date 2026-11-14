using System.Drawing;
using System.Numerics;

namespace GameTest;

/// <summary>
/// XNA 2.0 <c>SpriteBatch.Draw(texture, destinationRectangle, null, color, rotation, origin, ...)</c> geometry,
/// in XNA pixels ((0,0) top-left, y down). No Yak2D references.
/// </summary>
public static class SpriteMath
{
    /// <summary>
    /// Corners TL, TR, BR, BL of the drawn quad. dest.X/Y is where the origin lands; origin is in
    /// source-texture pixels and scales with the destination size; rotation is radians about the
    /// origin, positive = clockwise on screen (y down).
    /// </summary>
    public static Vector2[] Corners(RectangleF dest, Vector2 texSize, Vector2 originTexPx, float rotation)
    {
        var scale = new Vector2(dest.Width / texSize.X, dest.Height / texSize.Y);
        var originScreen = originTexPx * scale;
        float cos = MathF.Cos(rotation);
        float sin = MathF.Sin(rotation);
        var at = new Vector2(dest.X, dest.Y);

        Vector2 Place(float x, float y)
        {
            var l = new Vector2(x, y) - originScreen;
            return new Vector2(l.X * cos - l.Y * sin, l.X * sin + l.Y * cos) + at;
        }

        return new[]
        {
            Place(0, 0),
            Place(dest.Width, 0),
            Place(dest.Width, dest.Height),
            Place(0, dest.Height),
        };
    }

    /// <summary>Centre of the drawn quad in XNA pixels: midpoint of TL and BR.</summary>
    public static Vector2 Centre(RectangleF dest, Vector2 texSize, Vector2 originTexPx, float rotation)
    {
        var c = Corners(dest, texSize, originTexPx, rotation);
        return (c[0] + c[2]) * 0.5f;
    }

    /// <summary>
    /// The only XNA→Yak2D coordinate conversion: XNA pixels on the 1024x768 surface (top-left origin,
    /// y down) to Yak2D screen space for a 1024x768 camera, assumed centre origin with y up
    /// (provisional until the --sprite-test view confirms it).
    /// </summary>
    public static Vector2 XnaToYak(Vector2 p) =>
        new(p.X - Letterbox.VirtualWidth / 2f, Letterbox.VirtualHeight / 2f - p.Y);
}
