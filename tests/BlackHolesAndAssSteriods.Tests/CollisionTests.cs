using GameTest;

namespace BlackHolesAndAssSteriods.Tests;

public class CollisionTests
{
    private const float Dt = 1f / 60f;

    private static Simulation NewSim(int seed = 1) => new(new Random(seed));

    // ---- Bullets ------------------------------------------------------------------------

    [Fact]
    public void BulletKillsType1D60WithOneExplosionAndDebris()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        Assert.Empty(sim.MiniRockList);

        var ast = new Asteroid(300, 300, 0, 0, 60, 0, 1);
        Assert.Equal(60f, ast.Health);
        sim.AsteroidList.Add(ast);
        var bul = new Bullet(300, 300, 0, 0, 0);
        sim.BulletList.Add(bul);

        sim.CheckForCollisions();

        Assert.Equal(0f, ast.Health);
        Assert.False(ast.Alive);
        Assert.Equal(new[] { "explosion" }, sim.SoundEvents);
        Assert.True(bul.Alive); // the killing bullet survives (2660)
        Assert.Equal(36, sim.MiniRockList.Count); // (int)(60 * 0.6)
        Assert.Equal(1, sim.NumberOfAsteroidsDestroyed);
        Assert.True(ast.HaveExploded);
    }

    [Fact]
    public void Type3NeedsThreeHitsAndJustHitClearsOnFifthStep()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        var ast = new Asteroid(300, 300, 0, 0, 60, 0, 3);
        Assert.Equal(180f, ast.Health);
        sim.AsteroidList.Add(ast);
        sim.NumberOfAsteroids = sim.AsteroidList.Count;

        sim.BulletList.Add(new Bullet(300, 300, 0, 0, 0));
        sim.Step(Dt, default);
        Assert.Equal(120f, ast.Health);
        Assert.True(ast.JustHit);
        Assert.True(ast.Alive);

        // Timer 1/60 per step: 0.0667 after step 4 (not > 0.07), 0.0833 after step 5.
        for (int step = 2; step <= 4; step++)
        {
            sim.Step(Dt, default);
            Assert.True(ast.JustHit, $"step {step}");
        }
        sim.Step(Dt, default);
        Assert.False(ast.JustHit);

        sim.BulletList.Add(new Bullet(300, 300, 0, 0, 0));
        sim.Step(Dt, default);
        Assert.Equal(60f, ast.Health);
        Assert.True(ast.Alive);
        Assert.Empty(sim.SoundEvents);

        sim.BulletList.Add(new Bullet(300, 300, 0, 0, 0));
        sim.Step(Dt, default);
        Assert.Equal(0f, ast.Health);
        Assert.False(ast.Alive);
        Assert.Equal(new[] { "explosion" }, sim.SoundEvents);
    }

    // ---- Holes --------------------------------------------------------------------------

    [Fact]
    public void SwallowAddsMassRecomputesDiameterThenShrinksEachPass()
    {
        var sim = NewSim();
        var hole = Assert.Single(sim.BlackHoleList);
        Assert.Equal(75, hole.Diameter);

        // Distance 30: within 75*0.4/2 + 40*0.85/2 = 32, outside 75*0.13/2 + 17 = 21.875.
        var ast = new Asteroid(542, 384, 0, 0, 40, 0, 1);
        sim.AsteroidList.Add(ast);
        float mass0 = hole.Mass;

        sim.CheckForCollisions();

        Assert.Equal(new[] { "exphitast" }, sim.SoundEvents);
        Assert.True(ast.HitByAsteroid);
        Assert.False(ast.HasHitCentre);
        Assert.Equal(-1f, ast.Health);
        Assert.Equal(mass0 + 0.0005f * Simulation.AsteroidMass(ast), hole.Mass, 1e-3); // D still 40
        Assert.Equal((int)(2.0 * Math.Pow(hole.Mass * 3.0 / (4.0 * Math.PI * 0.003f), 1.0 / 3.0)), hole.Diameter);

        ast.XSpeed = 100;
        ast.YSpeed = 50;
        sim.CheckForCollisions();
        Assert.Equal(38, ast.Diameter); // (int)(40 / (double)1.05f)
        Assert.Equal(100f / 1.45f, ast.XSpeed);
        Assert.Equal(50f / 1.45f, ast.YSpeed);
        Assert.False(ast.Alive);
        Assert.Single(sim.SoundEvents); // no new sound

        sim.CheckForCollisions();
        Assert.Equal(36, ast.Diameter);
        Assert.Single(sim.SoundEvents);
    }

    [Fact]
    public void CentreHitFreezesOnNextGravityPass()
    {
        var sim = NewSim();
        var ast = new Asteroid(513, 384, 50, 0, 40, 0, 1);
        sim.AsteroidList.Add(ast);
        sim.NumberOfAsteroids = sim.AsteroidList.Count;

        sim.Step(Dt, default);
        Assert.True(ast.HasHitCentre);
        Assert.True(ast.HitByAsteroid);

        sim.Step(Dt, default);
        Assert.Equal(0f, ast.XSpeed);
        Assert.Equal(0f, ast.YSpeed);
    }

    [Fact]
    public void InsideHoleRadiiForD73Hole()
    {
        var h = new BlackHole(0, 0, 73, 0f, new Random(1));
        // (73/2)*0.6 = 21.6; +3 for bullets = 24.6, +2 for mini rocks = 23.6.
        Assert.True(Simulation.InsideHole(h, 24.5f, 0, Simulation.BulletSize / 2));
        Assert.False(Simulation.InsideHole(h, 24.7f, 0, Simulation.BulletSize / 2));
        Assert.True(Simulation.InsideHole(h, 23.5f, 0, Simulation.MiniRockSize / 2));
        Assert.False(Simulation.InsideHole(h, 23.7f, 0, Simulation.MiniRockSize / 2));
    }

    [Fact]
    public void MiniRockAndBulletAtHoleCentreAreRemoved()
    {
        var sim = NewSim();
        sim.NumberOfAsteroids = 0;
        var hole = sim.BlackHoleList[0];
        var rock = new MiniRock(hole.XPosition, hole.YPosition, 0, 0);
        sim.MiniRockList.Add(rock);
        var bul = new Bullet(hole.XPosition, hole.YPosition, 0, 0, 0);
        sim.BulletList.Add(bul);

        sim.Step(Dt, default);
        Assert.DoesNotContain(rock, sim.MiniRockList);
        Assert.False(bul.Alive); // flagged in UpdatePositions

        sim.Step(Dt, default);
        Assert.DoesNotContain(bul, sim.BulletList); // removed by the next RemoveDeadObjects
    }

    // ---- Asteroid vs asteroid -----------------------------------------------------------

    [Fact]
    public void HeadOnEqualMassesSwapVelocities()
    {
        var a = new Asteroid(100, 100, 80, 0, 60, 0, 1);
        var b = new Asteroid(150, 100, -80, 0, 60, 0, 1);

        Simulation.ResolveAsteroidCollision(a, b, Simulation.AsteroidMass(a), Simulation.AsteroidMass(b));

        Assert.Equal(-80f, a.XSpeed, 1e-3f);
        Assert.Equal(0f, a.YSpeed, 1e-3f);
        Assert.Equal(80f, b.XSpeed, 1e-3f);
        Assert.Equal(0f, b.YSpeed, 1e-3f);
        Assert.Equal(a.XSpeed, a.VelocityVectorX);
        Assert.Equal(b.XSpeed, b.VelocityVectorX);
    }

    [Fact]
    public void ObliqueUnequalMassesConserveMomentum()
    {
        var a = new Asteroid(200, 200, 30, -10, 60, 0, 2);
        var b = new Asteroid(170, 180, -20, 40, 40, 0, 1);
        double ma = Simulation.AsteroidMass(a);
        double mb = Simulation.AsteroidMass(b);

        double px0 = ma * a.XSpeed + mb * b.XSpeed;
        double py0 = ma * a.YSpeed + mb * b.YSpeed;
        double p0 = Math.Sqrt(px0 * px0 + py0 * py0);

        Simulation.ResolveAsteroidCollision(a, b, (float)ma, (float)mb);

        double px1 = ma * a.XSpeed + mb * b.XSpeed;
        double py1 = ma * a.YSpeed + mb * b.YSpeed;

        // Relative to |sum m*v|: masses are ~1e5, so an absolute 1e-3 is below float precision.
        Assert.True(Math.Abs(px1 - px0) <= 1e-3 * p0, $"x momentum {px0} -> {px1}");
        Assert.True(Math.Abs(py1 - py0) <= 1e-3 * p0, $"y momentum {py0} -> {py1}");
        Assert.NotEqual(30f, a.XSpeed); // something actually happened
    }

    [Fact]
    public void VerticalContactStaysFinite()
    {
        var a = new Asteroid(100, 100, 5, 40, 60, 0, 1);
        var b = new Asteroid(100, 140, -3, -40, 40, 0, 1);

        Simulation.ResolveAsteroidCollision(a, b, Simulation.AsteroidMass(a), Simulation.AsteroidMass(b));

        foreach (var x in new[] { a, b })
        {
            Assert.True(float.IsFinite(x.XSpeed) && float.IsFinite(x.YSpeed));
            Assert.True(float.IsFinite(x.VelocityVectorX) && float.IsFinite(x.VelocityVectorY));
            Assert.True(float.IsFinite(x.XPosition) && float.IsFinite(x.YPosition));
        }
        Assert.Equal(100f, a.XPosition);
        Assert.Equal(100f, b.XPosition);
    }

    [Fact]
    public void CoincidentCentresAreSkipped()
    {
        var a = new Asteroid(100, 100, 10, 0, 60, 0, 1);
        var b = new Asteroid(100, 100, -5, 3, 40, 0, 1);

        Simulation.ResolveAsteroidCollision(a, b, Simulation.AsteroidMass(a), Simulation.AsteroidMass(b));

        Assert.Equal(10f, a.XSpeed);
        Assert.Equal(0f, a.YSpeed);
        Assert.Equal(-5f, b.XSpeed);
        Assert.Equal(3f, b.YSpeed);
        Assert.Equal(100f, a.XPosition);
        Assert.Equal(100f, b.YPosition);
    }

    // ---- Explosion animation ------------------------------------------------------------

    [Fact]
    public void ExplosionFramesForD80ThenTrueDeadThenRemoved()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        var ast = new Asteroid(300, 300, 0, 0, 80, 0, 1) { Alive = false };
        sim.AsteroidList.Add(ast);
        sim.NumberOfAsteroids = sim.AsteroidList.Count;

        var expected = new List<int> { 1, 2, 3, 4, 4, 4 };
        for (int f = 5; f <= 27; f++) expected.Add(f);
        Assert.Equal(29, expected.Count);

        var seen = new List<int>();
        for (int i = 0; i < 29; i++)
        {
            sim.Step(Dt, default);
            seen.Add(ast.Frame);
            Assert.False(ast.TrueDead);
        }
        Assert.Equal(expected, seen);

        sim.Step(Dt, default); // 30
        Assert.True(ast.TrueDead);
        Assert.Contains(ast, sim.AsteroidList);

        sim.Step(Dt, default); // 31
        Assert.DoesNotContain(ast, sim.AsteroidList);
    }

    // ---- Detonate all -------------------------------------------------------------------

    [Fact]
    public void DetonateAllStartsTenExplosionsWithDebrisAndNoSound()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        var asts = new List<Asteroid>();
        for (int i = 0; i < 10; i++)
        {
            var a = new Asteroid(100 + 80 * i, 300, 0, 0, 60, 0, 1); // 80 apart > 51: no contact
            asts.Add(a);
            sim.AsteroidList.Add(a);
        }
        sim.NumberOfAsteroids = 10;

        sim.Step(Dt, new SimInput { DetonateAll = true });
        Assert.Empty(sim.SoundEvents);
        sim.Step(Dt, default);
        Assert.Empty(sim.SoundEvents);

        foreach (var a in asts)
        {
            Assert.False(a.Alive);
            Assert.True(a.HaveExploded);
            Assert.Equal(1, a.Frame);
            Assert.False(a.TrueDead);
        }
        Assert.Equal(10, sim.NumberOfAsteroidsDestroyed);
        Assert.InRange(sim.MiniRockList.Count, 360, 362); // 10 * 36 debris + edge rocks
    }

    // ---- Soak ---------------------------------------------------------------------------

    [Fact]
    public void TenThousandStepSoakWithThreeHolesAndConstantFireStaysFinite()
    {
        var sim = NewSim(21);
        sim.Step(Dt, new SimInput { AddBlackHole = true });
        sim.Step(Dt, new SimInput { AddBlackHole = true });
        Assert.Equal(3, sim.BlackHoleList.Count);
        Assert.Equal(20, sim.NumberOfAsteroids);

        for (int i = 0; i < 10_000; i++)
        {
            sim.Step(Dt, new SimInput { Fire = true, KeyLeft = (i / 100) % 2 == 1 });

            Check(sim.ShipPositionVector.X, sim.ShipPositionVector.Y, sim.ShipVelocity.X, sim.ShipVelocity.Y, "ship", i);
            Check(sim.xspeed, sim.yspeed, sim.ShipRotation, sim.RotationSpeed, "ship state", i);
            foreach (var a in sim.AsteroidList)
            {
                Check(a.XPosition, a.YPosition, a.XSpeed, a.YSpeed, "asteroid", i);
                Check(a.VelocityVectorX, a.VelocityVectorY, a.RotationAngle, a.Health, "asteroid vector", i);
            }
            foreach (var b in sim.BulletList)
                Check(b.XPosition, b.YPosition, b.XSpeed, b.YSpeed, "bullet", i);
            foreach (var m in sim.MiniRockList)
                Check(m.XPosition, m.YPosition, m.XSpeed, m.YSpeed, "mini rock", i);
            foreach (var h in sim.BlackHoleList)
                Check(h.Mass, h.XPosition, h.YPosition, h.RotationAngle, "hole", i);
        }

        Assert.True(sim.NumberOfAsteroidsDestroyed > 0);
    }

    // Allocates the message only on failure; the soak makes millions of these checks.
    private static void Check(float a, float b, float c, float d, string what, int step)
    {
        if (!(float.IsFinite(a) && float.IsFinite(b) && float.IsFinite(c) && float.IsFinite(d)))
            Assert.Fail($"{what} step {step}: non-finite value ({a}, {b}, {c}, {d})");
    }
}
