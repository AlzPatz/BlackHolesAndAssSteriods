using System.Numerics;
using RectangleF = System.Drawing.RectangleF;
using Yak2D;

namespace GameTest;

/// <summary>
/// The play-field part of the original Draw (1365-1799) as calls on <see cref="SpriteLayer"/>.
/// Reads <see cref="Simulation"/> state only: every per-frame state change the original made in
/// Draw now happens in the step (Simulation.AdvanceAnimations). Uses Yak2D's <see cref="Colour"/>
/// value type but no Yak2D service. Bare line numbers point into legacy/GravityWell.cs.
/// </summary>
public static class PlayfieldRenderer
{
    // Bullet tail placement (188-189).
    public const float BulletDistanceScaler = 0.5f;
    public const float BulletTailScale = 0.8f;

    /// <summary>XNA Color.MidnightBlue (25, 25, 112), the black hole tint (1463).</summary>
    public static readonly Colour MidnightBlue = new(25f / 255f, 25f / 255f, 112f / 255f, 1f);

    /// <summary>XNA Color.Red (255, 0, 0), the asteroid tint while JustHit (1664).</summary>
    public static readonly Colour Red = new(1f, 0f, 0f, 1f);

    /// <summary>Black hole Frame → texture (1467-1478).</summary>
    public static readonly string[] BlackHoleTextureByFrame =
    {
        "BlackHole0", "BlackHole1", "BlackHole2", "BlackHole3", "BlackHole2", "BlackHole1",
        "BlackHole0", "BlackHole4", "BlackHole5", "BlackHole6", "BlackHole5", "BlackHole4",
    };

    // Index = frame number; index 0 is unused (frames start at 1 in the original's if-chains).
    private static readonly string?[] BulletTextureByFrame =
        { null, "Bullet1", "Bullet2", "Bullet3", "Bullet4", "Bullet5", "Bullet6" };

    // TailFrame 0 → BulletEnd1, 1 → BulletEnd2 (1554-1555).
    private static readonly string[] BulletTailTextureByFrame = { "BulletEnd1", "BulletEnd2" };

    private static readonly string?[] EngineTextureByFrame =
        { null, "EngineFire1", "EngineFire2", "EngineFire3", "EngineFire4", "EngineFire5", "EngineFire6" };

    // Type 1..3 (1667-1669).
    private static readonly string?[] AsteroidTextureByType = { null, "Asteroid", "Asteroid2", "Asteroid3" };

    private static readonly string?[] ExplosionTextureByFrame = BuildExplosionNames();

    private static string?[] BuildExplosionNames()
    {
        var names = new string?[28];
        for (int i = 1; i <= 27; i++) names[i] = "AstExp" + i;
        return names;
    }

    /// <summary>Texture for a black hole frame, or null when out of range (the original drew nothing).</summary>
    public static string? BlackHoleTexture(int frame) =>
        (uint)frame < (uint)BlackHoleTextureByFrame.Length ? BlackHoleTextureByFrame[frame] : null;

    private static string? Lookup(string?[] table, int index) =>
        (uint)index < (uint)table.Length ? table[index] : null;

    /// <summary>Bullet tail rotation from the unit direction of travel, by quadrant (1506-1551).</summary>
    public static float BulletTailRotation(Vector2 u)
    {
        if (u.X > 0)
        {
            if (u.Y > 0) return +(float)(Math.Atan(u.Y / u.X) + (Math.PI / 2)); // TempSide 4 (1550)
            return -(float)Math.Atan(u.X / u.Y);                                  // TempSide 2 (1540)
        }
        if (u.Y > 0) return +(float)(Math.Atan(u.Y / u.X) - (Math.PI / 2));      // TempSide 3 (1545)
        return -(float)Math.Atan(u.X / u.Y);                                      // TempSide 1 (1535)
    }

    /// <summary>Ship origin: (Width / 2 as int division, 2/3 of Height) (589-604).</summary>
    public static Vector2 ShipOrigin(Vector2 texSize) =>
        new((int)texSize.X / 2, (float)((2.0 / 3.0) * texSize.Y));

    /// <summary>Texture centre with the original's int division (612-613, 641-644, 731-732).</summary>
    private static Vector2 CentreOrigin(Vector2 texSize) =>
        new((int)texSize.X / 2, (int)texSize.Y / 2);

    /// <summary>
    /// One frame of the play field, in the original call order: optional Neb, black holes,
    /// bullets (tail then body), ship, mini rocks, asteroids and explosions.
    /// </summary>
    public static void Draw(SpriteLayer sprites, Simulation sim, bool displayBackground)
    {
        // Background at its own size, top left (1382). YakHost swaps in the radial-blurred Neb
        // surface (RadialBlur / Shaders/RadialBlurFragment.glsl) when it submits this quad.
        if (displayBackground)
        {
            var neb = sprites.SizeOf("Neb");
            sprites.DrawStretched("Neb", 0, 0, neb.X, neb.Y);
        }

        // Black holes (1443-1480). Every BH origin uses BH0's size (612-625).
        var bhOrigin = CentreOrigin(sprites.SizeOf("BlackHole0"));
        foreach (BlackHole BLACK in sim.BlackHoleList)
        {
            var tex = BlackHoleTexture(BLACK.Frame);
            if (tex == null) continue;
            var rect = new RectangleF((int)BLACK.XPosition, (int)BLACK.YPosition, BLACK.Diameter, BLACK.Diameter);
            sprites.Draw(tex, rect, MidnightBlue, BLACK.RotationAngle, bhOrigin);
        }

        // Bullets, tail then body (1486-1569).
        const int BulletSize = Simulation.BulletSize;
        foreach (Bullet B in sim.BulletList)
        {
            // Zero movement gives NaN here, as in the original (1495-1497).
            var UnitDistance = Vector2.Normalize(new Vector2(B.XPosition - B.LastXPosition, B.YPosition - B.LastYPosition));

            var tailTex = Lookup(BulletTailTextureByFrame, B.TailFrame);
            if (tailTex != null)
            {
                var tailRect = new RectangleF(
                    (int)(B.XPosition - (UnitDistance.X * BulletDistanceScaler * BulletSize)),
                    (int)(B.YPosition - (UnitDistance.Y * BulletDistanceScaler * BulletSize)),
                    (int)(BulletSize * BulletTailScale),
                    (int)(BulletSize * 1.5 * BulletTailScale));
                sprites.Draw(tailTex, tailRect, Colour.White, BulletTailRotation(UnitDistance),
                    CentreOrigin(sprites.SizeOf(tailTex)));
            }

            var bodyTex = Lookup(BulletTextureByFrame, B.Frame);
            if (bodyTex != null)
            {
                var bodyRect = new RectangleF((int)B.XPosition, (int)B.YPosition, BulletSize, BulletSize);
                sprites.Draw(bodyTex, bodyRect, Colour.White, B.Rotation, CentreOrigin(sprites.SizeOf(bodyTex)));
            }
        }

        // Ship (1587-1612).
        var shipTex = !sim.boolEngines ? "Ship" : Lookup(EngineTextureByFrame, sim.intEngineFrame);
        if (shipTex != null)
        {
            var shipRect = new RectangleF((int)sim.ShipPositionVector.X, (int)sim.ShipPositionVector.Y,
                Simulation.ShipDimension, Simulation.ShipDimension);
            sprites.Draw(shipTex, shipRect, Colour.White, sim.ShipRotation, ShipOrigin(sprites.SizeOf(shipTex)));
        }

        // Mini rocks (1616-1631).
        var miniRockOrigin = CentreOrigin(sprites.SizeOf("MinRock"));
        foreach (MiniRock MR in sim.MiniRockList)
        {
            var rect = new RectangleF((int)MR.XPosition, (int)MR.YPosition, Simulation.MiniRockSize, Simulation.MiniRockSize);
            sprites.Draw("MinRock", rect, Colour.White, 0f, miniRockOrigin);
        }

        // Asteroids and explosions (1637-1752). Every explosion origin uses AstExp1's size (654-707).
        var expOrigin = CentreOrigin(sprites.SizeOf("AstExp1"));
        foreach (Asteroid AST in sim.AsteroidList)
        {
            if (AST.Alive)
            {
                var tex = Lookup(AsteroidTextureByType, AST.Type);
                if (tex == null) continue;
                var rect = new RectangleF((int)AST.XPosition, (int)AST.YPosition, AST.Diameter, AST.Diameter);
                sprites.Draw(tex, rect, AST.JustHit ? Red : Colour.White, AST.RotationAngle,
                    CentreOrigin(sprites.SizeOf(tex)));
            }
            else if (!AST.TrueDead)
            {
                var tex = Lookup(ExplosionTextureByFrame, AST.Frame);
                if (tex == null) continue;
                var rect = new RectangleF((int)AST.XPosition, (int)AST.YPosition, AST.Diameter * 3, AST.Diameter * 3);
                sprites.Draw(tex, rect, Colour.White, AST.RotationAngle, expOrigin);
            }
        }
    }
}
