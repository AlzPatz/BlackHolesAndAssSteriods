using System.Numerics;
using GameTest;
using Game = global::GravityWell.GravityWell;

namespace BlackHolesAndAssSteriods.Tests;

public class SimulationTests
{
    private const float Dt = 1f / 60f;

    private static Simulation NewSim(int seed = 1) => new(new Random(seed));

    // ---- Start hole ---------------------------------------------------------------------

    [Fact]
    public void StartHoleMassAndDiameterTruncation()
    {
        var sim = NewSim();
        var hole = Assert.Single(sim.BlackHoleList);
        Assert.Equal(512f, hole.XPosition);
        Assert.Equal(384f, hole.YPosition);
        Assert.Equal(175f, hole.RotationSpeed);

        // Float density 0.003f and integer D/2 = 37: 636.52435 as a float.
        Assert.Equal(636.52, hole.Mass, 0.01);
        Assert.Equal(75, hole.Diameter);

        hole.CalculateNewDiameterAndRectangle();
        Assert.Equal(73, hole.Diameter); // 73.9999991 truncated

        var sim2 = NewSim();
        sim2.Step(Dt, default);
        Assert.Equal(73, sim2.BlackHoleList[0].Diameter);
    }

    [Fact]
    public void StartFrameComesFromPassedRandomInRange()
    {
        var frames = new HashSet<int>();
        for (int seed = 0; seed < 200; seed++)
        {
            int f = new BlackHole(0, 0, 75, 1f, new Random(seed)).Frame;
            Assert.InRange(f, 0, 11);
            frames.Add(f);
            Assert.Equal(f, new BlackHole(0, 0, 75, 1f, new Random(seed)).Frame);
        }
        Assert.True(frames.Count > 1);
    }

    // ---- Gravity ------------------------------------------------------------------------

    [Theory]
    [InlineData(50, 382.0, 5730.0, 8400.0)]
    [InlineData(100, 95.5, 1432.0, 2100.0)]
    [InlineData(200, 23.9, 358.0, 525.0)]
    public void GravityMatchesReferenceTable(int r, double shipAndAsteroid, double bullet, double miniRock)
    {
        var sim = NewSim();
        var hole = sim.BlackHoleList[0];
        float hx = hole.XPosition, hy = hole.YPosition;

        sim.ShipPositionVector = new Vector2(hx + r, hy);
        var ast = new Asteroid(hx, hy + r, 0, 0, 40, 0, 1);
        sim.AsteroidList.Add(ast);
        sim.NumberOfAsteroids = sim.AsteroidList.Count; // nothing spawns or is removed
        var bul = new Bullet(hx - r, hy, 0, 0, 0);
        sim.BulletList.Add(bul);
        var rock = new MiniRock(hx, hy - r, 0, 0);
        sim.MiniRockList.Add(rock);

        sim.Step(Dt, default);

        Assert.Contains(ast, sim.AsteroidList);
        AssertWithinHalfPercent(shipAndAsteroid, Length(sim.ShipVelocity.X, sim.ShipVelocity.Y) / Dt, "ship");
        AssertWithinHalfPercent(shipAndAsteroid, Length(ast.XSpeed, ast.YSpeed) / Dt, "asteroid");
        AssertWithinHalfPercent(bullet, Length(bul.XSpeed, bul.YSpeed) / Dt, "bullet");
        AssertWithinHalfPercent(miniRock, Length(rock.XSpeed, rock.YSpeed) / Dt, "mini rock");

        // Pull points at the hole.
        Assert.True(sim.ShipVelocity.X < 0);
        Assert.True(ast.YSpeed < 0);
        Assert.True(bul.XSpeed > 0);
        Assert.True(rock.YSpeed > 0);
    }

    [Fact]
    public void BodyAtHoleCentreIsSkippedNotNaN()
    {
        var sim = NewSim();
        var hole = sim.BlackHoleList[0];
        sim.ShipPositionVector = new Vector2(hole.XPosition, hole.YPosition);
        var ast = new Asteroid(hole.XPosition, hole.YPosition, 0, 0, 40, 0, 1);
        sim.AsteroidList.Add(ast);
        sim.NumberOfAsteroids = 1;
        var bul = new Bullet(hole.XPosition, hole.YPosition, 0, 0, 0);
        sim.BulletList.Add(bul);
        var rock = new MiniRock(hole.XPosition, hole.YPosition, 0, 0);
        sim.MiniRockList.Add(rock);

        sim.Step(Dt, default);

        Assert.Equal(Vector2.Zero, sim.ShipVelocity);
        Assert.Equal(0f, ast.XSpeed);
        Assert.Equal(0f, ast.YSpeed);
        Assert.Equal(0f, bul.XSpeed);
        Assert.Equal(0f, bul.YSpeed);
        Assert.Equal(0f, rock.XSpeed);
        Assert.Equal(0f, rock.YSpeed);
    }

    // ---- Ship speed cap -----------------------------------------------------------------

    [Fact]
    public void ShipAtLightSpeedIsRescaledAfterGravity()
    {
        var sim = NewSim();
        sim.xspeed = 900f;
        sim.ShipVelocity = new Vector2(900f, 0f);

        sim.Step(Dt, default);

        Assert.Equal(895.5, Length(sim.ShipVelocity.X, sim.ShipVelocity.Y), 0.01);
    }

    [Fact]
    public void ThrustPastCapIsCancelled()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        sim.xspeed = 895f;
        sim.ShipVelocity = new Vector2(895f, 0f);
        sim.ShipRotation = (float)(Math.PI / 2); // heading along +x

        sim.Step(Dt, new SimInput { KeyUp = true });

        Assert.True(sim.boolEngines);
        Assert.Equal(895f, sim.ShipVelocity.X);
        Assert.Equal(895f, sim.xspeed);
    }

    [Fact]
    public void ThrustBelowCapIsApplied()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        sim.xspeed = 800f;
        sim.ShipVelocity = new Vector2(800f, 0f);
        sim.ShipRotation = (float)(Math.PI / 2);

        sim.Step(Dt, new SimInput { KeyUp = true });

        // Gamma = sqrt(1 - 800^2/900^2) = 0.458; dv = 800 * 0.458 / 60 = 6.11.
        Assert.Equal(806.11, sim.ShipVelocity.X, 0.05);
    }

    // ---- Spin ---------------------------------------------------------------------------

    [Fact]
    public void KeyLeftOneStepIsBrakedBecauseStickBranchClearsTurnThrust()
    {
        var sim = NewSim();
        sim.Step(Dt, new SimInput { KeyLeft = true });
        Assert.False(sim.IsTurnThrust);
        Assert.Equal(-0.12f / 1.1f, sim.RotationSpeed, 1e-6f);
    }

    [Fact]
    public void KeyLeftOneStepWithoutControlAssistIsUnbraked()
    {
        var sim = NewSim();
        sim.ControlAssist = false;
        sim.Step(Dt, new SimInput { KeyLeft = true });
        Assert.Equal(-0.12f, sim.RotationSpeed, 1e-6f);
    }

    [Fact]
    public void ToggleControlAssistFlips()
    {
        var sim = NewSim();
        Assert.True(sim.ControlAssist);
        sim.Step(Dt, new SimInput { ToggleControlAssist = true });
        Assert.False(sim.ControlAssist);
        sim.Step(Dt, new SimInput { ToggleControlAssist = true });
        Assert.True(sim.ControlAssist);
    }

    // ---- Wrap ---------------------------------------------------------------------------

    [Theory]
    [InlineData(1125f, -75f)]
    [InlineData(-101f, 1099f)]
    public void ShipWrapsX(float x, float expected)
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        sim.ShipPositionVector = new Vector2(x, 300f);
        sim.Step(Dt, default);
        Assert.Equal(expected, sim.ShipPositionVector.X);
        Assert.Equal(300f, sim.ShipPositionVector.Y);
    }

    [Fact]
    public void FastAsteroidWrapIsDeleted()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        sim.NumberOfAsteroids = 1;
        var ast = new Asteroid(1123f, 300f, 1600f, 0f, 40, 0f, 1);
        sim.AsteroidList.Add(ast);

        sim.Step(Dt, default);
        Assert.Equal(-50f, ast.XPosition);
        Assert.True(ast.TrueDead);
        Assert.False(ast.Alive);
        Assert.Contains(ast, sim.AsteroidList);

        sim.Step(Dt, default);
        Assert.DoesNotContain(ast, sim.AsteroidList);
    }

    [Fact]
    public void SlowAsteroidWrapIsKept()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        sim.NumberOfAsteroids = 1;
        var ast = new Asteroid(1123f, 300f, 1400f, 0f, 40, 0f, 1);
        sim.AsteroidList.Add(ast);

        sim.Step(Dt, default);
        sim.Step(Dt, default);
        Assert.False(ast.TrueDead);
        Assert.Contains(ast, sim.AsteroidList);
    }

    // ---- Spawning -----------------------------------------------------------------------

    [Fact]
    public void AsteroidTypeAndSideOdds()
    {
        const int N = 100_000;
        var rng = new Random(12345);
        var types = new int[4];
        for (int i = 0; i < N; i++) types[Simulation.RollAsteroidType(rng)]++;
        Assert.Equal(0, types[0]);
        Assert.Equal(0.60, types[1] / (double)N, 0.01);
        Assert.Equal(0.01, types[2] / (double)N, 0.01);
        Assert.Equal(0.39, types[3] / (double)N, 0.01);

        var sides = new int[4];
        for (int i = 0; i < N; i++) sides[Simulation.RollSide(rng)]++;
        Assert.Equal(1.0 / 6, sides[0] / (double)N, 0.01);
        Assert.Equal(1.0 / 3, sides[1] / (double)N, 0.01);
        Assert.Equal(1.0 / 3, sides[2] / (double)N, 0.01);
        Assert.Equal(1.0 / 6, sides[3] / (double)N, 0.01);
    }

    [Fact]
    public void AsteroidsSpawnOnePerStepUntilTarget()
    {
        var sim = NewSim(3);
        Assert.Empty(sim.AsteroidList);
        Assert.Equal(20, sim.NumberOfAsteroids);

        for (int i = 1; i <= 20; i++)
        {
            sim.Step(Dt, default);
            Assert.Equal(i, sim.AsteroidList.Count);
        }
        for (int i = 0; i < 30; i++)
        {
            sim.Step(Dt, default);
            Assert.Equal(20, sim.AsteroidList.Count);
        }

        foreach (var a in sim.AsteroidList)
        {
            Assert.InRange(a.Diameter, 30, 79);
            Assert.Contains(a.Type, new[] { 1, 2, 3 });
        }
    }

    [Fact]
    public void AsteroidTargetInputs()
    {
        var sim = NewSim();
        sim.Step(Dt, new SimInput { AsteroidTargetUp = true });
        Assert.Equal(21, sim.NumberOfAsteroids);
        sim.Step(Dt, new SimInput { AsteroidTargetDown = true });
        Assert.Equal(20, sim.NumberOfAsteroids);
        sim.Step(Dt, new SimInput { AsteroidTargetZero = true });
        Assert.Equal(0, sim.NumberOfAsteroids);
        sim.Step(Dt, new SimInput { AsteroidTargetDown = true });
        Assert.Equal(0, sim.NumberOfAsteroids);
    }

    [Fact]
    public void MiniRockEdgeSpawningStopsAt300()
    {
        var sim = NewSim(5);
        sim.BlackHoleList.Clear(); // rocks stay at rest at the edge
        for (int i = 1; i <= 300; i++)
        {
            sim.Step(Dt, default);
            Assert.Equal(i, sim.MiniRockList.Count);
        }
        for (int i = 0; i < 50; i++)
        {
            sim.Step(Dt, default);
            Assert.Equal(300, sim.MiniRockList.Count);
        }
    }

    [Fact]
    public void MiniRockCountNeverPasses300WithHole()
    {
        var sim = NewSim(6);
        for (int i = 0; i < 400; i++)
        {
            sim.Step(Dt, default);
            Assert.True(sim.MiniRockList.Count <= 300);
        }
    }

    [Fact]
    public void MiniRocksPast2500DropOldestOnePerStep()
    {
        var sim = NewSim();
        sim.BlackHoleList.Clear();
        for (int i = 0; i < 2600; i++) sim.MiniRockList.Add(new MiniRock(500f, 400f, 0f, 0f));

        for (int expected = 2599; expected >= 2499; expected--)
        {
            var first = sim.MiniRockList[0];
            var second = sim.MiniRockList[1];
            sim.Step(Dt, default);
            Assert.Equal(expected, sim.MiniRockList.Count);
            Assert.DoesNotContain(first, sim.MiniRockList);
            Assert.Same(second, sim.MiniRockList[0]);
        }

        // Under 2500 but over 300: no add, no remove.
        sim.Step(Dt, default);
        Assert.Equal(2499, sim.MiniRockList.Count);
    }

    // ---- Holes --------------------------------------------------------------------------

    [Fact]
    public void AddedHolesNeverOverlap()
    {
        var sim = NewSim(7);
        for (int i = 0; i < 50; i++)
        {
            int before = sim.BlackHoleList.Count;
            sim.Step(Dt, new SimInput { AddBlackHole = true });
            Assert.Equal(before + 1, sim.BlackHoleList.Count);

            var holes = sim.BlackHoleList;
            for (int a = 0; a < holes.Count; a++)
            {
                for (int b = a + 1; b < holes.Count; b++)
                {
                    double dx = holes[a].XPosition - holes[b].XPosition;
                    double dy = holes[a].YPosition - holes[b].YPosition;
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    Assert.True(dist > holes[a].Diameter / 2 + holes[b].Diameter / 2,
                        $"step {i}: holes {a} and {b} overlap (d={dist}, D={holes[a].Diameter},{holes[b].Diameter})");
                }
            }

            // Keep room so the uncapped retry loop always finishes.
            if (holes.Count > 6) holes.RemoveAt(0);
        }
    }

    [Fact]
    public void RemoveHoleRemovesOldest()
    {
        var sim = NewSim(8);
        sim.Step(Dt, new SimInput { AddBlackHole = true });
        sim.Step(Dt, new SimInput { AddBlackHole = true });
        Assert.Equal(3, sim.BlackHoleList.Count);

        var oldest = sim.BlackHoleList[0];
        var next = sim.BlackHoleList[1];
        sim.Step(Dt, new SimInput { RemoveBlackHole = true });
        Assert.Equal(2, sim.BlackHoleList.Count);
        Assert.DoesNotContain(oldest, sim.BlackHoleList);
        Assert.Same(next, sim.BlackHoleList[0]);

        sim.BlackHoleList.Clear();
        sim.Step(Dt, new SimInput { RemoveBlackHole = true }); // empty list: no throw
        Assert.Empty(sim.BlackHoleList);
    }

    [Fact]
    public void HoleFrameTiming()
    {
        var sim = NewSim();
        var hole = sim.BlackHoleList[0];
        hole.Frame = 0;
        hole.FrameCount = 0;

        for (int i = 0; i < 10; i++) sim.Step(Dt, default);
        Assert.Equal(0, hole.Frame);
        sim.Step(Dt, default);
        Assert.Equal(1, hole.Frame); // 11 steps

        for (int i = 11; i < 121; i++) sim.Step(Dt, default);
        Assert.Equal(11, hole.Frame);
        for (int i = 121; i < 132; i++) sim.Step(Dt, default);
        Assert.Equal(0, hole.Frame); // 132 steps
    }

    // ---- Stability ----------------------------------------------------------------------

    [Fact]
    public void SixHundredStepsWithThreeHolesStayFinite()
    {
        var sim = NewSim(11);
        sim.Step(Dt, new SimInput { AddBlackHole = true });
        sim.Step(Dt, new SimInput { AddBlackHole = true });
        Assert.Equal(3, sim.BlackHoleList.Count);

        bool firedAny = false;
        for (int i = 0; i < 600; i++)
        {
            var input = new SimInput
            {
                KeyUp = i >= 60 && i < 240,
                Fire = i >= 120 && i < 480,
                KeyLeft = i >= 200 && i < 260,
                KeyRight = i >= 300 && i < 330,
            };
            sim.Step(Dt, input);
            firedAny |= sim.BulletList.Count > 0;

            AssertFinite(sim.ShipPositionVector.X, sim.ShipPositionVector.Y, sim.ShipVelocity.X, sim.ShipVelocity.Y, $"ship step {i}");
            AssertFinite(sim.xspeed, sim.yspeed, sim.ShipRotation, sim.RotationSpeed, $"ship state step {i}");
            foreach (var a in sim.AsteroidList)
                AssertFinite(a.XPosition, a.YPosition, a.XSpeed, a.YSpeed, $"asteroid step {i}");
            foreach (var a in sim.AsteroidList)
                AssertFinite(a.VelocityVectorX, a.VelocityVectorY, a.RotationAngle, 0f, $"asteroid vector step {i}");
            foreach (var b in sim.BulletList)
                AssertFinite(b.XPosition, b.YPosition, b.XSpeed, b.YSpeed, $"bullet step {i}");
            foreach (var m in sim.MiniRockList)
                AssertFinite(m.XPosition, m.YPosition, m.XSpeed, m.YSpeed, $"mini rock step {i}");
        }
        Assert.True(firedAny);
    }

    // ---- Game wiring --------------------------------------------------------------------

    [Fact]
    public void GameStepsSimFromInput()
    {
        var game = new Game(seed: 1);
        var src = new FakeInputSource();

        // Leave the menu: the Enter step itself does not run the sim.
        src.Keys.Add(Key.Enter);
        game.Tick(1f / 60f, src);
        Assert.False(game.Menu);
        Assert.Empty(game.Sim.AsteroidList);

        // Releasing Enter is the first play step: the sim runs and spawns its first asteroid.
        src.Clear();
        game.Tick(1f / 60f, src);
        Assert.Single(game.Sim.AsteroidList);
        Assert.Equal(0f, game.Sim.RotationSpeed);

        src.Keys.Add(Key.Left);
        Assert.Equal(1, game.Tick(1f / 60f, src));
        Assert.Equal(-0.12f / 1.1f, game.Sim.RotationSpeed, 1e-6f);

        src.Clear();
        src.Keys.Add(Key.OemPlus);
        game.Tick(1f / 60f, src);
        Assert.Single(game.Sim.BlackHoleList);
        src.Clear();
        game.Tick(1f / 60f, src); // release adds the hole
        Assert.Equal(2, game.Sim.BlackHoleList.Count);
    }

    [Fact]
    public void InputMapRawKeysIgnoreStick()
    {
        var src = new FakeInputSource { LeftStickX = -0.9f, LeftStickY = 0.9f };
        var map = new InputMap();
        map.Step(src);
        Assert.True(map.IsDown(InputAction.SpinLeft));
        Assert.True(map.IsDown(InputAction.Thrust));
        Assert.False(map.KeyLeftDown);
        Assert.False(map.KeyRightDown);
        Assert.False(map.KeyUpDown);

        src.Clear();
        src.Keys.Add(Key.Up);
        src.Keys.Add(Key.Left);
        src.Keys.Add(Key.Right);
        map.Step(src);
        Assert.True(map.KeyUpDown);
        Assert.True(map.KeyLeftDown);
        Assert.True(map.KeyRightDown);
    }

    // ---- Helpers ------------------------------------------------------------------------

    private static double Length(float x, float y) => Math.Sqrt((double)x * x + (double)y * y);

    private static void AssertWithinHalfPercent(double expected, double actual, string what)
    {
        Assert.True(Math.Abs(actual - expected) <= 0.005 * expected,
            $"{what}: expected {expected} within 0.5%, got {actual}");
    }

    private static void AssertFinite(float a, float b, float c, float d, string what)
    {
        Assert.True(float.IsFinite(a) && float.IsFinite(b) && float.IsFinite(c) && float.IsFinite(d),
            $"{what}: non-finite value ({a}, {b}, {c}, {d})");
    }
}
