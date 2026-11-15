using System.Numerics;

namespace GameTest;

/// <summary>
/// One fixed step's worth of player input, already reduced to what the original read.
/// Keyboard keys are raw key state; the stick values are already dead-zoned
/// (see <see cref="InputMap.StickX"/> and <see cref="InputMap.StickY"/>).
/// </summary>
public record struct SimInput
{
    /// <summary>Keyboard Left held (legacy 1142).</summary>
    public bool KeyLeft { get; init; }
    /// <summary>Keyboard Right held (legacy 1158).</summary>
    public bool KeyRight { get; init; }
    /// <summary>Keyboard Up held (legacy 1213).</summary>
    public bool KeyUp { get; init; }
    /// <summary>Fire held, keyboard Space or pad A (legacy 1258, 1305).</summary>
    public bool Fire { get; init; }
    /// <summary>Keyboard Space held; only keyboard shots play fire2 (1347); pad A is silent (1258-1299).</summary>
    public bool KeyFire { get; init; }
    public bool AddBlackHole { get; init; }
    public bool RemoveBlackHole { get; init; }
    public bool AsteroidTargetUp { get; init; }
    public bool AsteroidTargetDown { get; init; }
    public bool AsteroidTargetZero { get; init; }
    public bool DetonateAll { get; init; }
    public bool ToggleControlAssist { get; init; }
    /// <summary>Stick spin, x - 0.3*sign x beyond the 0.3 deadzone, else 0 (legacy 1173-1176).</summary>
    public float StickSpin { get; init; }
    /// <summary>Stick thrust, y - 0.2 beyond 0.2, else 0 (legacy 1181-1191).</summary>
    public float StickThrust { get; init; }
}

/// <summary>
/// The play-state simulation of legacy/GravityWell.cs as plain C#: ship, black holes, gravity,
/// motion, asteroid / bullet / mini rock spawning and wrap, collisions, swallowing, explosions
/// and debris. Names and values follow the original; bare line numbers in comments point into
/// legacy/GravityWell.cs. Sounds leave the simulation only as strings in
/// <see cref="SoundEvents"/>; the simulation never touches audio or graphics.
/// </summary>
public sealed class Simulation
{
    // Screen; the original read Viewport.Width/Height.
    public const int Width = 1024;
    public const int Height = 768;

    // Constants (123-226).
    public const float MinimumBHDiameter = 40.0f;
    public const float MaximumBHDiameter = 200.0f;
    public const float MiniBHSpinSpeed = 1.0f;
    public const float MaxBHSpinSPeed = 10.0f;

    public const float GravStrengthMaxInAsteroid = 1000.0f;
    public const float TurnBrakeForce = 1.1f;
    public const float MiniRockMaxSpeed = 800.0f;

    public const float AsteroidMaxStartSpeed = 450.0f;
    public const float AsteroidMaxStartRotationSpeed = 0.2f;
    public const int AsteroidMaxdiameter = 80;
    public const int AsteroidMindiameter = 30;
    public const float TimeInSecondsBetweenBulletFrames = 0.01f;
    public const float MaxAsteroidSpeedBeforeRemoval = 1500.0f;

    public const float SpeedOfLight = 900.0f;

    public const int NumberOfMiniRocks = 2500;
    public const int NumberOfMiniRocksEdge = 300;
    public const int MiniRockSize = 5;

    public const float BulletDistance = 35.0f;
    public const float BulletBasicSpeed = 500.0f;
    public const float TimeBetweenBullets = 0.1f;
    public const float MiniRockGravityScaler = 22.0f;
    public const float BulletGravityScaler = 15.0f;

    public const float Thrust = 800.0f;
    public const float SpinSpeed = 0.00015f;
    public const float G = 1500.0f;

    public const int ShipDimension = 50;

    // Collision and explosion constants (140-164, 186, 196).
    public const float BoundarySphereFactor = 0.85f;
    public const float BHBoundaryShereFactor = 0.4f;
    public const float BHBoundaryShereFactorCentre = 0.13f;
    public const float DistanceInBlackHoleFactor = 0.6f;
    public const float AsteroidBlackHoleFallSizeScaler = 1.05f;
    public const float AsteroidBalckHoleFallSpeedScaler = 1.45f;
    public const float BlackHoleMassAdditionScaleFactor = 0.0005f;
    public const float TimeOfRedAsteroid = 0.07f;
    public const float BulletStrength = 60.0f;
    public const float ExpRockSpeedFactor = 4.7f;
    public const float NumExpRocks = 0.6f;
    public const float TimeInSecondsBetweenAsteroidFrames = 0.015f;
    public const int BulletSize = 6;

    // Mutable game state with the original names.
    public bool ControlAssist = true;
    public int NumberOfAsteroidsDestroyed = 0;

    /// <summary>
    /// Sound outlet: the cue names ("fire2", "explosion", "exphitast") the original played during the
    /// last Step, in order. Cleared at the start of every Step; the game drains it after.
    /// </summary>
    public List<string> SoundEvents { get; } = new();
    /// <summary>The asteroid target count; PageUp/PageDown/Home change it.</summary>
    public int NumberOfAsteroids = 20;
    public float TimeBetweenBulletSum = 0.0f;

    // Ship (the original keeps it as game fields, no class).
    public Vector2 ShipPositionVector = new(100, 100);
    public Vector2 ShipVelocity = Vector2.Zero;
    public float xspeed = 0;
    public float yspeed = 0;
    public float ShipRotation = 0.0f;
    public int DegreesAngle = 0;
    public float RotationSpeed = 0.0f;
    public float Gamma;
    public float NewSpeedOfShip = 0.0f;
    public float SpeedOfShip = 0.0f;
    public bool IsTurnThrust = false;
    public bool boolEngines = false;
    public int intEngineFrame = 1;
    public int intEngineFrameCount = 0;

    public List<BlackHole> BlackHoleList { get; } = new();
    public List<Asteroid> AsteroidList { get; } = new();
    public List<Bullet> BulletList { get; } = new();
    public List<MiniRock> MiniRockList { get; } = new();

    // The game's single seeded Random; every roll in the sim comes from here.
    private readonly Random random;

    public Simulation(Random random)
    {
        this.random = random;

        // Central start hole (453).
        BlackHoleList.Add(new BlackHole(Width / 2, Height / 2, 75, 175.0f, random));
    }

    /// <summary>One fixed step in the original's play order (798-809), then the state the
    /// original changed inside Draw, in draw order.</summary>
    public void Step(float dt, in SimInput input)
    {
        SoundEvents.Clear();

        SpeedOfShip = (float)Math.Sqrt((double)(xspeed * xspeed) + (yspeed * yspeed));
        Gamma = (float)Math.Sqrt((double)(1 - (((SpeedOfShip * SpeedOfShip)) / ((SpeedOfLight * SpeedOfLight)))));
        CheckAsteroidCount();

        CalculateGravity(dt);
        CheckForCollisions();
        RemoveDeadObjects();

        CheckForMiniRocks();
        CheckForInput(dt, input);
        UpdatePositions(dt);

        AdvanceAnimations(dt);
    }

    /// <summary>Asteroid type roll (1950-1967): 99 gives type 2, under 60 type 1, else type 3.</summary>
    internal static int RollAsteroidType(Random random)
    {
        int RndType = random.Next(100);
        if (RndType > 98) return 2;
        if (RndType < 60) return 1;
        return 3;
    }

    /// <summary>
    /// Edge roll (1855, 1969). Convert.ToInt32 rounds half to even, so the odds are
    /// top 1/6, bottom 1/3, left 1/3, right 1/6. The bias is the original's.
    /// </summary>
    internal static int RollSide(Random random) => Convert.ToInt32(3 * random.NextDouble());

    // Position 100 px beyond the given edge (1858-1881, 1971-1994).
    private void EdgePosition(int Side, ref float RndX, ref float RndY)
    {
        if (Side == 0)
        {
            //Top
            RndY = -100;
            RndX = (float)(-100 + (random.NextDouble() * (Width + 200)));
        }
        if (Side == 1)
        {
            //Bottom
            RndY = 100 + Height;
            RndX = (float)(-100 + (random.NextDouble() * (Width + 200)));
        }
        if (Side == 2)
        {
            //Left
            RndX = -100;
            RndY = (float)(-100 + (random.NextDouble() * (Height + 200)));
        }
        if (Side == 3)
        {
            //Right
            RndX = 100 + Width;
            RndY = (float)(-100 + (random.NextDouble() * (Height + 200)));
        }
    }

    // 1915-2030: at most one asteroid added or removed per step.
    private void CheckAsteroidCount()
    {
        if (AsteroidList.Count > NumberOfAsteroids)
        {
            AsteroidList.RemoveAt(0);
        }

        if (AsteroidList.Count < NumberOfAsteroids)
        {
            float RndX = 0;
            float RndY = 0;
            float RndXS;
            float RndYS;
            int RndRad;
            float RndRSpeed;

            int RndType = RollAsteroidType(random);

            int Side = RollSide(random);
            EdgePosition(Side, ref RndX, ref RndY);

            bool FastEnough = false;
            do
            {
                RndXS = (float)((-AsteroidMaxStartSpeed / 2) + (random.NextDouble() * AsteroidMaxStartSpeed));
                RndYS = (float)((-AsteroidMaxStartSpeed / 2) + (random.NextDouble() * AsteroidMaxStartSpeed));

                if ((Math.Abs(RndXS) > AsteroidMaxStartSpeed / 30) || (Math.Abs(RndYS) > AsteroidMaxStartSpeed / 30))
                {
                    FastEnough = true;
                }
            } while (FastEnough == false);

            // 30-79: (int)(r*80) re-rolled while under 30 (2013-2016).
            do
            {
                RndRad = (int)(random.NextDouble() * AsteroidMaxdiameter);
            } while (RndRad < AsteroidMindiameter);

            // Radians per frame (applied once per step in AdvanceAnimations).
            RndRSpeed = (float)((-AsteroidMaxStartRotationSpeed / 2) + (AsteroidMaxStartRotationSpeed * random.NextDouble()));

            AsteroidList.Add(new Asteroid(RndX, RndY, RndXS, RndYS, RndRad, RndRSpeed, RndType));
        }
    }

    // 2032-2190. Velocity only; positions move in UpdatePositions (semi-implicit Euler).
    private void CalculateGravity(float dt)
    {
        foreach (BlackHole hole in BlackHoleList)
        {
            double XDiff;
            double YDiff;
            double UnitX;
            double UnitY;
            double DistanceToMass;
            double GravStrength;

            float PercentageOfLightSquared;

            // Ship (2052-2083).
            XDiff = hole.XPosition - ShipPositionVector.X;
            YDiff = hole.YPosition - ShipPositionVector.Y;
            DistanceToMass = Math.Sqrt((XDiff * XDiff) + (YDiff * YDiff));

            // Deliberate deviation from the original: at r == 0 the original divides by zero
            // and the body's velocity becomes NaN. The port skips this hole's pull on that body
            // (here and for each body kind below) and keeps the rest of the per-hole logic.
            if (DistanceToMass != 0)
            {
                UnitX = XDiff / DistanceToMass;
                UnitY = YDiff / DistanceToMass;

                GravStrength = ((G * hole.Mass) / (((DistanceToMass) * (DistanceToMass))));

                xspeed = (float)(xspeed + (UnitX * GravStrength * dt));
                yspeed = (float)(yspeed + (UnitY * GravStrength * dt));
            }

            // Cap after each hole: rescale to 0.995c = 895.5 (2068-2079).
            NewSpeedOfShip = (float)((xspeed * xspeed) + (yspeed * yspeed));

            PercentageOfLightSquared = (float)(SpeedOfLight * .995);

            if (NewSpeedOfShip > (PercentageOfLightSquared * PercentageOfLightSquared))
            {
                NewSpeedOfShip = (float)Math.Sqrt(NewSpeedOfShip);

                xspeed = (float)(xspeed * ((SpeedOfLight * .995) / NewSpeedOfShip));
                yspeed = (float)(yspeed * ((SpeedOfLight * .995) / NewSpeedOfShip));
            }

            ShipVelocity.X = xspeed;
            ShipVelocity.Y = yspeed;

            // Asteroids (2087-2128).
            foreach (Asteroid ast in AsteroidList)
            {
                XDiff = hole.XPosition - ast.XPosition;
                YDiff = hole.YPosition - ast.YPosition;
                DistanceToMass = Math.Sqrt((XDiff * XDiff) + (YDiff * YDiff));

                if ((ast.Health < 0) && (ast.HasHitCentre == true))
                {
                    ast.XSpeed = 0;
                    ast.YSpeed = 0;
                }
                else if (DistanceToMass != 0) // r == 0: deliberate deviation, see above.
                {
                    UnitX = XDiff / DistanceToMass;
                    UnitY = YDiff / DistanceToMass;

                    GravStrength = ((G * hole.Mass) / (((DistanceToMass) * (DistanceToMass))));

                    if ((ast.HitByAsteroid == true) && (GravStrength > GravStrengthMaxInAsteroid)) GravStrength = GravStrengthMaxInAsteroid;

                    ast.XSpeed = (float)(ast.XSpeed + (UnitX * GravStrength * dt));
                    ast.YSpeed = (float)(ast.YSpeed + (UnitY * GravStrength * dt));
                }

                ast.VelocityVectorX = ast.XSpeed;
                ast.VelocityVectorY = ast.YSpeed;
            }

            // Bullets (2131-2149).
            foreach (Bullet b in BulletList)
            {
                XDiff = hole.XPosition - b.XPosition;
                YDiff = hole.YPosition - b.YPosition;
                DistanceToMass = Math.Sqrt((XDiff * XDiff) + (YDiff * YDiff));
                if (DistanceToMass == 0) continue; // deliberate deviation, see above.

                UnitX = XDiff / DistanceToMass;
                UnitY = YDiff / DistanceToMass;

                GravStrength = ((G * hole.Mass) / (((DistanceToMass) * (DistanceToMass))));

                b.XSpeed = (float)(b.XSpeed + (UnitX * GravStrength * BulletGravityScaler * dt));
                b.YSpeed = (float)(b.YSpeed + (UnitY * GravStrength * BulletGravityScaler * dt));
            }

            // Mini rocks (2153-2186).
            foreach (MiniRock MR in MiniRockList)
            {
                float NewSpeedOfRock;

                XDiff = hole.XPosition - MR.XPosition;
                YDiff = hole.YPosition - MR.YPosition;
                DistanceToMass = Math.Sqrt((XDiff * XDiff) + (YDiff * YDiff));

                if (DistanceToMass != 0) // r == 0: deliberate deviation, see above.
                {
                    UnitX = XDiff / DistanceToMass;
                    UnitY = YDiff / DistanceToMass;

                    GravStrength = ((G * hole.Mass) / (((DistanceToMass) * (DistanceToMass))));

                    MR.XSpeed = (float)(MR.XSpeed + (UnitX * GravStrength * MiniRockGravityScaler * dt));
                    MR.YSpeed = (float)(MR.YSpeed + (UnitY * GravStrength * MiniRockGravityScaler * dt));
                }

                NewSpeedOfRock = (float)((MR.XSpeed * MR.XSpeed) + (MR.YSpeed * MR.YSpeed));

                if (NewSpeedOfRock > (MiniRockMaxSpeed * MiniRockMaxSpeed))
                {
                    NewSpeedOfRock = (float)Math.Sqrt(NewSpeedOfRock);

                    MR.XSpeed = (float)(MR.XSpeed * ((MiniRockMaxSpeed) / NewSpeedOfRock));
                    MR.YSpeed = (float)(MR.YSpeed * ((MiniRockMaxSpeed) / NewSpeedOfRock));
                }
            }
        }
    }

    /// <summary>Relative asteroid mass (2512): integer D/2 and 3.141, not pi.</summary>
    internal static float AsteroidMass(Asteroid A) =>
        (float)(A.Density * (4.0 / 3.0) * 3.141 * ((A.Diameter / 2) * (A.Diameter / 2) * (A.Diameter / 2)));

    /// <summary>
    /// Bullet / mini rock inside a hole (2228-2235, 2361-2368): the hole sphere has radius
    /// (D/2)*0.6 with integer D/2; the body sphere has the given radius.
    /// </summary>
    internal static bool InsideHole(BlackHole BH, float x, float y, int radius) =>
        SpheresOverlap(BH.XPosition, BH.YPosition, (BH.Diameter / 2) * DistanceInBlackHoleFactor, x, y, radius);

    // Debris burst (2540-2562, 2674-2696). Two draws per rock from the one seeded Random,
    // angle first, then the speed scaler; the original built its own unseeded generator (2494).
    private void SpawnDebris(Asteroid AST)
    {
        float Angle;
        float RockSpeedScaler;
        float RndXS;
        float RndYS;

        for (int i = 0; i < (int)(AST.Diameter * NumExpRocks); i++)
        {
            Angle = (float)(.01 + (random.NextDouble() * Math.PI * 2 * .95));
            RockSpeedScaler = (float)random.NextDouble() + 1.0f;

            RndXS = (float)(AST.XSpeed + (AST.Diameter / RockSpeedScaler * ExpRockSpeedFactor * Math.Sin(Angle)));
            RndYS = (float)(AST.YSpeed - (AST.Diameter / RockSpeedScaler * ExpRockSpeedFactor * Math.Cos(Angle)));

            MiniRockList.Add(new MiniRock(AST.XPosition, AST.YPosition, RndXS, RndYS));
        }
    }

    /// <summary>Elastic asteroid-asteroid bounce and separation (2728-2775).</summary>
    internal static void ResolveAsteroidCollision(Asteroid AST, Asteroid AST2, float ASTMass, float AST2Mass)
    {
        Vector2 d = new(AST.XPosition - AST2.XPosition, AST.YPosition - AST2.YPosition);
        float Distance = d.Length();

        // Deliberate deviation from 2768: the original computes the separation distance as
        // (x1 - x2) / UnitDistance.X, which is NaN or infinite on an exactly vertical contact
        // or coincident centres. The port uses |c1 - c2|, equal to the original whenever
        // n.X != 0, and skips the pair when the centres coincide.
        if (Distance == 0) return;

        Vector2 UnitDistance = d / Distance;

        Vector2 ASTVelocity = new(AST.XSpeed, AST.YSpeed);
        Vector2 AST2Velocity = new(AST2.XSpeed, AST2.YSpeed);

        float ASTComponent = Vector2.Dot(ASTVelocity, UnitDistance);
        float AST2Component = Vector2.Dot(AST2Velocity, UnitDistance);

        float optimizedP = (float)((2.0 * (ASTComponent - AST2Component)) / (ASTMass + AST2Mass));

        Vector2 NewASTVelocity = ASTVelocity - (optimizedP * AST2Mass * UnitDistance);
        Vector2 NewAST2Velocity = AST2Velocity + (optimizedP * ASTMass * UnitDistance);

        AST.XSpeed = NewASTVelocity.X;
        AST.YSpeed = NewASTVelocity.Y;

        AST2.XSpeed = NewAST2Velocity.X;
        AST2.YSpeed = NewAST2Velocity.Y;

        AST.VelocityVectorX = AST.XSpeed;
        AST.VelocityVectorY = AST.YSpeed;

        AST2.VelocityVectorX = AST2.XSpeed;
        AST2.VelocityVectorY = AST2.YSpeed;

        float NumberToCorrect = (((AST.Diameter / 2) + (AST2.Diameter / 2)) * BoundarySphereFactor) - Distance;

        AST.XPosition = AST.XPosition + (NumberToCorrect * UnitDistance.X);
        AST.YPosition = AST.YPosition + (NumberToCorrect * UnitDistance.Y);
        AST2.XPosition = AST2.XPosition - (NumberToCorrect * UnitDistance.X);
        AST2.YPosition = AST2.YPosition - (NumberToCorrect * UnitDistance.Y);
    }

    // 2490-2786. The ship is never tested, as in the original.
    internal void CheckForCollisions()
    {
        foreach (Asteroid AST in AsteroidList)
        {
            if ((AST.Alive == true) || (AST.HitByAsteroid == true))
            {
                // The original's BoundingSphere BAsteroid (2510): taken once, before any change.
                float astX = AST.XPosition;
                float astY = AST.YPosition;
                float astR = (AST.Diameter * BoundarySphereFactor) / 2;
                float ASTMass = AsteroidMass(AST);

                // Ordered to explode, or falling into a hole (2517-2575).
                if (AST.Health < 0)
                {
                    AST.Alive = false;
                    AST.RotationSpeed = 0;
                    AST.JustHit = false;

                    if (AST.HitByAsteroid == false)
                    {
                        // Detonation: no sound on this path.
                        NumberOfAsteroidsDestroyed += 1;

                        if (AST.HaveExploded == false)
                        {
                            AST.HaveExploded = true;
                            SpawnDebris(AST);
                        }
                    }
                    else
                    {
                        // Swallowed: shrink and slow every step while it falls in.
                        AST.Diameter = (int)((double)AST.Diameter / AsteroidBlackHoleFallSizeScaler);
                        AST.XSpeed = AST.XSpeed / AsteroidBalckHoleFallSpeedScaler;
                        AST.YSpeed = AST.YSpeed / AsteroidBalckHoleFallSpeedScaler;
                    }
                }

                // Evaluated once; the bullet and asteroid loops sit inside it as in the original.
                if (AST.HitByAsteroid == false)
                {
                    // Holes (2589-2625).
                    foreach (BlackHole BH in BlackHoleList)
                    {
                        if (SpheresOverlap(astX, astY, astR, BH.XPosition, BH.YPosition, (BH.Diameter * BHBoundaryShereFactor) / 2))
                        {
                            if (AST.Health >= 0) SoundEvents.Add("exphitast");
                            AST.Health = -1;
                            AST.HitByAsteroid = true;

                            BH.Mass += BlackHoleMassAdditionScaleFactor * AsteroidMass(AST);

                            if (SpheresOverlap(astX, astY, astR, BH.XPosition, BH.YPosition, (BH.Diameter * BHBoundaryShereFactorCentre) / 2))
                            {
                                AST.HasHitCentre = true;
                            }

                            BH.CalculateNewDiameterAndRectangle();
                        }
                    }

                    // Bullets (2633-2706).
                    foreach (Bullet BUL in BulletList)
                    {
                        if (SpheresOverlap(astX, astY, astR, BUL.XPosition, BUL.YPosition, (BulletSize * BoundarySphereFactor) / 2) && (BUL.Alive == true))
                        {
                            if (AST.Health > 0.0f)
                            {
                                AST.Health = AST.Health - BulletStrength;
                                AST.JustHit = true;
                                AST.JustHitTimer = 0.0f;

                                AST.Alive = true;
                                BUL.Alive = false;
                            }
                            if (AST.Health <= 0.0f)
                            {
                                NumberOfAsteroidsDestroyed += 1;
                                SoundEvents.Add("explosion");

                                // Quirk kept from 2660: the killing bullet survives and flies on.
                                BUL.Alive = true;
                                AST.Alive = false;

                                AST.RotationSpeed = 0;
                                AST.JustHit = false;

                                if (AST.HaveExploded == false)
                                {
                                    AST.HaveExploded = true;
                                    SpawnDebris(AST);
                                }
                            }
                        }
                    }

                    // Other asteroids (2710-2784), only when both are Alive.
                    foreach (Asteroid AST2 in AsteroidList)
                    {
                        if (AST != AST2)
                        {
                            if (SpheresOverlap(AST2.XPosition, AST2.YPosition, (AST2.Diameter * BoundarySphereFactor) / 2, astX, astY, astR)
                                && (AST.Alive == true) && (AST2.Alive == true))
                            {
                                ResolveAsteroidCollision(AST, AST2, ASTMass, AsteroidMass(AST2));
                            }
                        }
                    }
                }
            }
        }
    }

    // 2791-2858. Filters instead of the original's index-shifting RemoveAt loop.
    private void RemoveDeadObjects()
    {
        AsteroidList.RemoveAll(A => A.TrueDead);
        BulletList.RemoveAll(B => !B.Alive);
        MiniRockList.RemoveAll(MR => !MR.Alive);
    }

    // 1824-1907: one edge rock at rest per step while under 300; past 2500 drop the oldest.
    private void CheckForMiniRocks()
    {
        if (MiniRockList.Count < NumberOfMiniRocks)
        {
            if (MiniRockList.Count < NumberOfMiniRocksEdge)
            {
                float RndX = 0;
                float RndY = 0;

                int Side = RollSide(random);
                EdgePosition(Side, ref RndX, ref RndY);

                MiniRockList.Add(new MiniRock(RndX, RndY, 0.0f, 0.0f));
            }
        }
        else
        {
            MiniRockList.RemoveAt(0);
        }
    }

    // 840-1360, in the original's order. Exit/fullscreen/nebula are handled by the game.
    private void CheckForInput(float dt, in SimInput input)
    {
        // Add hole (871-938 / 963-1022). Like the original, the retry loop has no attempt cap.
        if (input.AddBlackHole)
        {
            int x;
            int y;
            int diameter;
            int rspeed;
            bool doneBH;

            do
            {
                doneBH = true;

                x = (int)(random.NextDouble() * Width);
                y = (int)(random.NextDouble() * Height);
                diameter = (int)(MinimumBHDiameter + (random.NextDouble() * MaximumBHDiameter));
                rspeed = (int)(MiniBHSpinSpeed + (MaxBHSpinSPeed * random.NextDouble()));

                foreach (BlackHole A in BlackHoleList)
                {
                    if (SpheresOverlap(A.XPosition, A.YPosition, A.Diameter / 2, x, y, diameter / 2)) doneBH = false;
                }
            } while (doneBH == false);

            BlackHoleList.Add(new BlackHole(x, y, diameter, rspeed, random));
        }

        // Remove the oldest hole (941-958 / 1024-1034).
        if (input.RemoveBlackHole && BlackHoleList.Count > 0)
        {
            BlackHoleList.RemoveAt(0);
        }

        // Turn braking toggle (1047-1077).
        if (input.ToggleControlAssist)
        {
            ControlAssist = !ControlAssist;
        }

        // Asteroid target (1080-1102).
        if (input.AsteroidTargetUp)
        {
            NumberOfAsteroids += 1;
        }
        if (input.AsteroidTargetDown)
        {
            if (NumberOfAsteroids > 0) NumberOfAsteroids -= 1;
        }
        if (input.AsteroidTargetZero) NumberOfAsteroids = 0;
        if (input.DetonateAll)
        {
            foreach (Asteroid A in AsteroidList)
            {
                A.Health = -1;
            }
        }

        // Spin (1142-1169).
        if (input.KeyLeft)
        {
            IsTurnThrust = true;
            RotationSpeed -= (float)(Thrust * SpinSpeed);
        }
        if (input.KeyRight)
        {
            IsTurnThrust = true;
            RotationSpeed += (float)(Thrust * SpinSpeed);
        }

        // Stick spin (1173-1178). Quirk kept from 1178: the else runs every update, even with
        // no pad, so keyboard turning is still braked by control assist while held.
        if (input.StickSpin != 0)
        {
            IsTurnThrust = true;
            RotationSpeed += (float)(Thrust * SpinSpeed * input.StickSpin);
        }
        else IsTurnThrust = false;

        // Pad thrust (1181-1209).
        if (input.StickThrust > 0)
        {
            boolEngines = true;
            ApplyThrust(input.StickThrust * Thrust * Gamma, dt);
        }
        else boolEngines = false;

        // Keyboard thrust (1213-1252).
        if (input.KeyUp)
        {
            boolEngines = true;
            ApplyThrust(Thrust * Gamma, dt);
        }

        // Fire (1258-1351). Space and pad A are one action here, so dt is added once per step.
        if (input.Fire)
        {
            TimeBetweenBulletSum += dt;
            if (TimeBetweenBulletSum > TimeBetweenBullets)
            {
                TimeBetweenBulletSum = 0.0f;

                float txspeed = (float)(ShipVelocity.X + (BulletBasicSpeed * Math.Sin(ShipRotation)));
                float tyspeed = (float)(ShipVelocity.Y - (BulletBasicSpeed * Math.Cos(ShipRotation)));

                float txposition = (float)(ShipPositionVector.X + (BulletDistance * Math.Sin(ShipRotation)));
                float typosition = (float)(ShipPositionVector.Y - (BulletDistance * Math.Cos(ShipRotation)));

                // Verbatim from 1336, precedence bug included (360/2*pi, not 360/(2*pi));
                // only P4 drawing reads it.
                int rotation = (int)((360.0 / 2 * Math.PI) * ShipRotation);

                BulletList.Add(new Bullet(txposition, typosition, txspeed, tyspeed, rotation));

                // Only the keyboard branch played fire2 (1347); the pad branch is silent.
                if (input.KeyFire) SoundEvents.Add("fire2");
            }
        }
    }

    // 1186-1208 / 1220-1242: thrust along the heading using the original's whole-degree
    // sin/cos tables (441-448); cancelled if it would pass 0.995c.
    private void ApplyThrust(double thrustTimesGamma, float dt)
    {
        DegreesAngle = (int)((360.0 / (2 * Math.PI)) * ShipRotation);
        if (DegreesAngle == 360) DegreesAngle = 0;

        double sin = Math.Sin((double)DegreesAngle * 2 * Math.PI / 360);
        double cos = Math.Cos((double)DegreesAngle * 2 * Math.PI / 360);

        xspeed = xspeed + (float)((thrustTimesGamma * sin) * dt);
        yspeed = yspeed - (float)((thrustTimesGamma * cos) * dt);

        NewSpeedOfShip = (float)Math.Sqrt((double)(xspeed * xspeed) + (yspeed * yspeed));

        if (NewSpeedOfShip > (SpeedOfLight * .995))
        {
            xspeed = ShipVelocity.X;
            yspeed = ShipVelocity.Y;
        }
        else
        {
            ShipVelocity.X = xspeed;
            ShipVelocity.Y = yspeed;
        }
    }

    // XNA BoundingSphere.Intersects for two circles in the z=0 plane, treated as overlapping
    // when distance <= r1 + r2.
    private static bool SpheresOverlap(float x1, float y1, float r1, float x2, float y2, float r2)
    {
        float dx = x1 - x2;
        float dy = y1 - y2;
        float r = r1 + r2;
        return (dx * dx) + (dy * dy) <= r * r;
    }

    // 2195-2481.
    private void UpdatePositions(float dt)
    {
        int MaxX = Width + 100;
        int MinX = -100;
        int MaxY = Height + 100;
        int MinY = -100;

        // Bullets: no wrap, gone 300 px off-screen (2208-2225).
        foreach (Bullet A in BulletList)
        {
            A.LastXPosition = A.XPosition;
            A.LastYPosition = A.YPosition;

            A.XPosition += A.XSpeed * dt;
            A.YPosition += A.YSpeed * dt;

            if ((A.XPosition < -(300)) || (A.XPosition > Width + (300)) || (A.YPosition < -(300)) || (A.YPosition > Height + (300)))
            {
                A.Alive = false;
            }

            // Inside a hole (2227-2238): flagged here, removed by the next RemoveDeadObjects.
            foreach (BlackHole BH in BlackHoleList)
            {
                if (InsideHole(BH, A.XPosition, A.YPosition, BulletSize / 2)) A.Alive = false;
            }
        }

        // Asteroids (2249-2333).
        foreach (Asteroid A in AsteroidList)
        {
            if (A.HasHitCentre == true)
            {
                A.VelocityVectorX = 0;
                A.VelocityVectorY = 0;
            }

            A.XPosition += A.VelocityVectorX * dt;
            A.YPosition += A.VelocityVectorY * dt;

            bool HasWrapped = false;
            bool done;
            do
            {
                done = false;

                if (A.XPosition > MaxX)
                {
                    A.XPosition = -50;
                    done = true;
                    HasWrapped = true;
                }
                else if (A.XPosition < MinX)
                {
                    A.XPosition = Width + 50;
                    done = true;
                    HasWrapped = true;
                }

                if (A.YPosition > MaxY)
                {
                    A.YPosition = -50;
                    HasWrapped = true;
                }
                else if (A.YPosition < MinY)
                {
                    A.YPosition = Height + 50;
                    done = true;
                    HasWrapped = true;
                }
            } while (done == true);

            // Too fast when wrapping: marked here, removed by the next step's RemoveDeadObjects.
            if (HasWrapped == true)
            {
                if ((Math.Abs(A.XSpeed) > MaxAsteroidSpeedBeforeRemoval) || (Math.Abs(A.YSpeed) > MaxAsteroidSpeedBeforeRemoval))
                {
                    A.Alive = false;
                    A.TrueDead = true;
                }
            }
        }

        // Mini rocks: move, then drop any 300 px off-screen or inside a hole
        // (2346-2390, 2395-2408).
        foreach (MiniRock MR in MiniRockList)
        {
            MR.XPosition += MR.XSpeed * dt;
            MR.YPosition += MR.YSpeed * dt;
        }
        MiniRockList.RemoveAll(MR =>
            (MR.XPosition < -(300)) || (MR.XPosition > Width + (300)) || (MR.YPosition < -(300)) || (MR.YPosition > Height + (300))
            || BlackHoleList.Exists(BH => InsideHole(BH, MR.XPosition, MR.YPosition, MiniRockSize / 2)));

        // Ship rotation (2424-2428).
        ShipRotation += (float)((Math.PI) * RotationSpeed * dt);
        if (ShipRotation < 0.0f) ShipRotation += (float)(2 * Math.PI);
        if (ShipRotation > (2 * Math.PI)) ShipRotation -= (float)(2 * Math.PI);

        // Ship move (2433).
        ShipPositionVector += ShipVelocity * dt;

        // Ship wrap (2453-2471); ShipDimension / 2 = 25.
        if (ShipPositionVector.X > MaxX)
        {
            ShipPositionVector.X = -50 - (ShipDimension / 2);
        }
        else if (ShipPositionVector.X < MinX)
        {
            ShipPositionVector.X = Width + (ShipDimension / 2) + 50;
        }

        if (ShipPositionVector.Y > MaxY)
        {
            ShipPositionVector.Y = -50 - (ShipDimension / 2);
        }
        else if (ShipPositionVector.Y < MinY)
        {
            ShipPositionVector.Y = Height + (ShipDimension / 2) + 50;
        }

        // Turn brake (2474).
        if (((ControlAssist == true) && (IsTurnThrust == false))) RotationSpeed = RotationSpeed / TurnBrakeForce;

        foreach (BlackHole B in BlackHoleList)
        {
            B.CalculateNewDiameterAndRectangle();
        }
    }

    // State the original changed inside Draw, in draw order, once per step.
    private void AdvanceAnimations(float dt)
    {
        // Holes (1445-1458).
        foreach (BlackHole BLACK in BlackHoleList)
        {
            ++BLACK.FrameCount;

            BLACK.RotationAngle += BLACK.RotationSpeed * dt;
            if (BLACK.RotationAngle > (Math.PI * 2)) BLACK.RotationAngle = 0.0f;

            if (BLACK.FrameCount > 10)
            {
                BLACK.FrameCount = 0;
                ++BLACK.Frame;
                if (BLACK.Frame > 11) BLACK.Frame = 0;
            }
        }

        // Bullet frame timers (1571-1580).
        foreach (Bullet B in BulletList)
        {
            B.BulletDelay += dt;

            if (B.BulletDelay > TimeInSecondsBetweenBulletFrames)
            {
                B.BulletDelay = 0.0f;
                ++B.Frame;
                ++B.TailFrame;
                if (B.Frame > 6) B.Frame = 1;
                if (B.TailFrame > 1) B.TailFrame = 0;
            }
        }

        // Ship engine frame (1595-1604).
        if (boolEngines)
        {
            intEngineFrameCount += 1;

            if (intEngineFrameCount > 0)
            {
                intEngineFrameCount = 0;

                ++intEngineFrame;
                if (intEngineFrame > 6)
                    intEngineFrame = 1;
            }
        }

        // Asteroid spin, radians per frame (1649-1652), then red flash and explosion
        // frames (1655-1718).
        foreach (Asteroid AST in AsteroidList)
        {
            AST.RotationAngle += AST.RotationSpeed;

            if (AST.RotationAngle > (2 * Math.PI)) AST.RotationAngle -= (float)(2 * Math.PI);
            if (AST.RotationAngle < 0) AST.RotationAngle += (float)(2 * Math.PI);

            if (AST.Alive == true)
            {
                // P4 draws it Red while JustHit.
                if (AST.JustHit == true)
                {
                    AST.JustHitTimer += dt;
                    if (AST.JustHitTimer > TimeOfRedAsteroid) AST.JustHit = false;
                }
            }
            else if (AST.TrueDead != true)
            {
                AST.FrameCount += dt;

                if (AST.FrameCount > TimeInSecondsBetweenAsteroidFrames * (AST.Diameter / 2) / 80.0f)
                {
                    AST.FrameCount = 0.0f;

                    // Frame 4 is shown three times.
                    if ((AST.Frame == 4) && (AST.HaveExtraFrame < 2))
                    {
                        --AST.Frame;
                        AST.HaveExtraFrame++;
                    }

                    ++AST.Frame;
                    if (AST.Frame > 27)
                    {
                        AST.HaveExtraFrame = 0;
                        AST.Alive = false;
                        AST.TrueDead = true;
                    }
                }
            }
        }
    }
}
