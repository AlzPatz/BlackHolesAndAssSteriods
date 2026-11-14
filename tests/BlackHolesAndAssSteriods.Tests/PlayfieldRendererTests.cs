using System.Numerics;
using GameTest;
using Yak2D;

namespace BlackHolesAndAssSteriods.Tests;

public class PlayfieldRendererTests
{
    // Float atan of the same expression; only float rounding can differ.
    private const float AngleTol = 1e-5f;
    // Ship origin Y is 2/3 * 629 = 419.3333; the ticket gives it to 3 decimals.
    private const float OriginTol = 1e-3f;

    private static SpriteLayer NewLayer()
    {
        var paths = TextureTable.ResolvePaths(Path.Combine(AppContext.BaseDirectory, "assets", "textures"));
        var sizes = new Dictionary<string, Vector2>();
        foreach (var (name, path) in paths) sizes[name] = TextureTable.ReadPngSize(path);
        var layer = new SpriteLayer(sizes);
        layer.BeginFrame();
        return layer;
    }

    private static Simulation EmptySim()
    {
        var sim = new Simulation(new Random(1));
        sim.BlackHoleList.Clear();
        sim.AsteroidList.Clear();
        sim.BulletList.Clear();
        sim.MiniRockList.Clear();
        sim.SoundEvents.Clear();
        return sim;
    }

    [Theory]
    [InlineData(0.6f, 0.8f)]
    [InlineData(0.6f, -0.8f)]
    [InlineData(-0.6f, 0.8f)]
    [InlineData(-0.6f, -0.8f)]
    public void BulletTailRotationUsesQuadrantFormula(float x, float y)
    {
        float expected =
            x > 0 && y > 0 ? (float)(Math.Atan(y / x) + Math.PI / 2) :
            x > 0 ? -(float)Math.Atan(x / y) :
            y > 0 ? (float)(Math.Atan(y / x) - Math.PI / 2) :
            -(float)Math.Atan(x / y);

        float actual = PlayfieldRenderer.BulletTailRotation(new Vector2(x, y));
        Assert.InRange(actual, expected - AngleTol, expected + AngleTol);
    }

    [Fact]
    public void BulletTailRotationQuadrantValues()
    {
        // atan(0.8/0.6) + pi/2, -atan(0.6/-0.8), atan(0.8/-0.6) - pi/2, -atan(-0.6/-0.8).
        Assert.InRange(PlayfieldRenderer.BulletTailRotation(new Vector2(0.6f, 0.8f)), 2.4981f - 1e-3f, 2.4981f + 1e-3f);
        Assert.InRange(PlayfieldRenderer.BulletTailRotation(new Vector2(0.6f, -0.8f)), 0.6435f - 1e-3f, 0.6435f + 1e-3f);
        Assert.InRange(PlayfieldRenderer.BulletTailRotation(new Vector2(-0.6f, 0.8f)), -2.4981f - 1e-3f, -2.4981f + 1e-3f);
        Assert.InRange(PlayfieldRenderer.BulletTailRotation(new Vector2(-0.6f, -0.8f)), -0.6435f - 1e-3f, -0.6435f + 1e-3f);
    }

    [Theory]
    [InlineData(0, "BlackHole0")]
    [InlineData(1, "BlackHole1")]
    [InlineData(2, "BlackHole2")]
    [InlineData(3, "BlackHole3")]
    [InlineData(4, "BlackHole2")]
    [InlineData(5, "BlackHole1")]
    [InlineData(6, "BlackHole0")]
    [InlineData(7, "BlackHole4")]
    [InlineData(8, "BlackHole5")]
    [InlineData(9, "BlackHole6")]
    [InlineData(10, "BlackHole5")]
    [InlineData(11, "BlackHole4")]
    public void BlackHoleFrameMapsToTexture(int frame, string texture)
    {
        Assert.Equal(texture, PlayfieldRenderer.BlackHoleTexture(frame));

        var sim = EmptySim();
        sim.BlackHoleList.Add(new BlackHole(512, 384, 75, 0f, new Random(1)) { Frame = frame });
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);
        var q = Assert.Single(layer.Quads, x => x.Texture.StartsWith("BlackHole"));
        Assert.Equal(texture, q.Texture);
        Assert.Equal(PlayfieldRenderer.MidnightBlue, q.Tint);
    }

    [Fact]
    public void BlackHoleFrameOutOfRangeDrawsNothing()
    {
        Assert.Null(PlayfieldRenderer.BlackHoleTexture(12));
        Assert.Null(PlayfieldRenderer.BlackHoleTexture(-1));
    }

    private static Simulation OneOfEach()
    {
        var sim = EmptySim();
        sim.BlackHoleList.Add(new BlackHole(512, 384, 75, 0f, new Random(1)) { Frame = 0 });
        // Moved by (3, 4): u = (0.6, 0.8). TailFrame starts at 1 (BulletEnd2), Frame at 1.
        sim.BulletList.Add(new Bullet(200, 200, 0, 0, 0) { LastXPosition = 197, LastYPosition = 196 });
        sim.MiniRockList.Add(new MiniRock(300, 300, 0, 0));
        sim.AsteroidList.Add(new Asteroid(400, 400, 0, 0, 40, 0f, 1));
        sim.AsteroidList.Add(new Asteroid(450, 450, 0, 0, 40, 0f, 2) { Alive = false, Frame = 5 });
        return sim;
    }

    [Fact]
    public void OneFrameDrawsInOriginalOrder()
    {
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, OneOfEach(), false);

        Assert.Equal(
            new[] { "BlackHole0", "BulletEnd2", "Bullet1", "Ship", "MinRock", "Asteroid", "AstExp5" },
            layer.Quads.Select(q => q.Texture).ToArray());
    }

    [Fact]
    public void NebulaIsDrawnFirstOnlyWhenOn()
    {
        var on = NewLayer();
        PlayfieldRenderer.Draw(on, OneOfEach(), true);
        Assert.Equal(
            new[] { "Neb", "BlackHole0", "BulletEnd2", "Bullet1", "Ship", "MinRock", "Asteroid", "AstExp5" },
            on.Quads.Select(q => q.Texture).ToArray());
        // Unscaled: Neb's own size.
        Assert.Equal(on.SizeOf("Neb"), new Vector2(on.Quads[0].Width, on.Quads[0].Height));

        var off = NewLayer();
        PlayfieldRenderer.Draw(off, OneOfEach(), false);
        Assert.DoesNotContain(off.Quads, q => q.Texture == "Neb");
    }

    [Fact]
    public void BulletTailIsFourBySevenAndUsesTailFrame()
    {
        var sim = OneOfEach();
        sim.BulletList[0].TailFrame = 0;
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);

        var tail = Assert.Single(layer.Quads, q => q.Texture.StartsWith("BulletEnd"));
        Assert.Equal("BulletEnd1", tail.Texture);
        Assert.Equal(4f, tail.Width);
        Assert.Equal(7f, tail.Height);
        Assert.Equal(PlayfieldRenderer.BulletTailRotation(new Vector2(0.6f, 0.8f)), tail.Rotation, AngleTol);

        var body = Assert.Single(layer.Quads, q => q.Texture == "Bullet1");
        Assert.Equal(6f, body.Width);
        Assert.Equal(6f, body.Height);
    }

    [Fact]
    public void ShipOriginForShipTexture()
    {
        var o = PlayfieldRenderer.ShipOrigin(new Vector2(614, 629));
        Assert.Equal(307f, o.X);
        Assert.InRange(o.Y, 419.333f - OriginTol, 419.333f + OriginTol);
        Assert.Equal(new Vector2(614, 629), NewLayer().SizeOf("Ship"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void ThrustingShipUsesEngineFireFrame(int k)
    {
        var sim = EmptySim();
        sim.boolEngines = true;
        sim.intEngineFrame = k;
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);

        var q = Assert.Single(layer.Quads);
        Assert.Equal("EngineFire" + k, q.Texture);
        Assert.Equal(50f, q.Width);
        Assert.Equal(50f, q.Height);
    }

    [Fact]
    public void IdleShipUsesShipTexture()
    {
        var sim = EmptySim();
        sim.boolEngines = false;
        sim.intEngineFrame = 3;
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);
        Assert.Equal("Ship", Assert.Single(layer.Quads).Texture);
    }

    [Fact]
    public void ShipQuadMatchesSpriteTestShipCase()
    {
        // Same placement as SpriteTestScene's (100, 100, 50, 50) Ship with origin (307, 419.333).
        var sim = EmptySim();
        sim.ShipPositionVector = new Vector2(100.7f, 100.9f); // truncated to (100, 100)
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);

        var q = Assert.Single(layer.Quads);
        Assert.InRange(q.CentreYak.X, -412f - OriginTol, -412f + OriginTol);
        Assert.InRange(q.CentreYak.Y, 292.333f - OriginTol, 292.333f + OriginTol);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AsteroidTintIsRedOnlyWhileJustHit(bool justHit)
    {
        var sim = EmptySim();
        sim.AsteroidList.Add(new Asteroid(400, 400, 0, 0, 40, 0f, 1) { JustHit = justHit });
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);

        var q = Assert.Single(layer.Quads, x => x.Texture == "Asteroid");
        Assert.Equal(justHit ? PlayfieldRenderer.Red : Colour.White, q.Tint);
        Assert.NotEqual(PlayfieldRenderer.Red, Colour.White);
    }

    [Theory]
    [InlineData(1, "Asteroid")]
    [InlineData(2, "Asteroid2")]
    [InlineData(3, "Asteroid3")]
    public void AsteroidTextureByType(int type, string texture)
    {
        var sim = EmptySim();
        sim.AsteroidList.Add(new Asteroid(400, 400, 0, 0, 40, 0f, type));
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);
        // The ship is always drawn, before the asteroids.
        var q = Assert.Single(layer.Quads, x => x.Texture != "Ship");
        Assert.Equal(texture, q.Texture);
        Assert.Equal(40f, q.Width);
        Assert.Equal(40f, q.Height);
    }

    [Fact]
    public void ExplosionIsThreeTimesDiameter()
    {
        var sim = EmptySim();
        sim.AsteroidList.Add(new Asteroid(400, 400, 0, 0, 37, 0f, 1) { Alive = false, Frame = 27 });
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);

        var q = Assert.Single(layer.Quads, x => x.Texture != "Ship");
        Assert.Equal("AstExp27", q.Texture);
        Assert.Equal(111f, q.Width);
        Assert.Equal(111f, q.Height);
        Assert.Equal(Colour.White, q.Tint);
    }

    [Theory]
    [InlineData(false, false, 0)]  // exploding, frame 0: nothing
    [InlineData(false, true, 5)]   // true dead: nothing
    public void DeadAsteroidsWithoutFrameDrawNothing(bool alive, bool trueDead, int frame)
    {
        var sim = EmptySim();
        sim.AsteroidList.Add(new Asteroid(400, 400, 0, 0, 40, 0f, 1) { Alive = alive, TrueDead = trueDead, Frame = frame });
        var layer = NewLayer();
        PlayfieldRenderer.Draw(layer, sim, false);
        Assert.Empty(layer.Quads.Where(q => q.Texture != "Ship"));
    }

    [Fact]
    public void DrawDoesNotChangeSimState()
    {
        var sim = OneOfEach();
        var hole = sim.BlackHoleList[0];
        var bullet = sim.BulletList[0];
        var ast = sim.AsteroidList[0];
        float holeAngle = hole.RotationAngle, astAngle = ast.RotationAngle;
        int holeFrame = hole.Frame, bulletFrame = bullet.Frame, tail = bullet.TailFrame;

        PlayfieldRenderer.Draw(NewLayer(), sim, true);

        Assert.Equal(holeAngle, hole.RotationAngle);
        Assert.Equal(holeFrame, hole.Frame);
        Assert.Equal(bulletFrame, bullet.Frame);
        Assert.Equal(tail, bullet.TailFrame);
        Assert.Equal(astAngle, ast.RotationAngle);
        Assert.Equal(1, sim.BlackHoleList.Count);
        Assert.Equal(2, sim.AsteroidList.Count);
    }

    [Fact]
    public void SizeOfUnknownTextureThrowsNamingIt()
    {
        var ex = Assert.Throws<KeyNotFoundException>(() => NewLayer().SizeOf("Nope"));
        Assert.Contains("Nope", ex.Message);
    }
}
