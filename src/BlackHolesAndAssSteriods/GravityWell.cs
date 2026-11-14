using GameTest;

namespace GravityWell;

/// <summary>
/// The game. A plain class with no window or audio dependency so tests can build it;
/// YakHost drives it. Gameplay arrives in P2-P5.
/// </summary>
public class GravityWell
{
    /// <summary>The game's single random generator. Every draw in the port comes from here.</summary>
    public Random Random { get; }

    public FixedStepClock Clock { get; } = new();

    public InputMap Input { get; } = new();

    public SoundManager? Sound { get; }

    /// <summary>The play-state simulation; draws its rolls from <see cref="Random"/>.</summary>
    public Simulation Sim { get; }

    /// <summary>Exit was pressed (Esc / Back); the host shuts down.</summary>
    public bool ExitRequested { get; private set; }

    /// <summary>A fullscreen toggle was pressed and the host hasn't handled it yet.</summary>
    public bool FullscreenToggleRequested { get; private set; }

    /// <summary>Draw the Neb background; F3 / right stick toggles it, off at start (138, 1105-1135).</summary>
    public bool DisplayBackground { get; private set; }

    public GravityWell(int? seed = null, Func<ISoundBackend>? soundFactory = null, string? baseDir = null)
    {
        Random = seed is int s ? new Random(s) : new Random();
        Sim = new Simulation(Random);
        if (soundFactory != null)
            Sound = SoundManager.Create(soundFactory, baseDir ?? AppContext.BaseDirectory);
    }

    /// <summary>Runs as many fixed 1/60 s steps as the frame time allows; returns the count.</summary>
    public int Tick(float frameDt, IInputSource src)
    {
        int n = Clock.Advance(frameDt);
        for (int i = 0; i < n; i++)
        {
            Input.Step(src);
            Update(FixedStepClock.StepSeconds);
        }
        return n;
    }

    /// <summary>Host calls this after toggling fullscreen.</summary>
    public void AcknowledgeFullscreenToggle() => FullscreenToggleRequested = false;

    protected virtual void Update(float dt)
    {
        if (Input.Fired(InputAction.Exit)) ExitRequested = true;
        if (Input.Fired(InputAction.ToggleFullscreen)) FullscreenToggleRequested = true;
        if (Input.Fired(InputAction.ToggleNebula)) DisplayBackground = !DisplayBackground;

        // No menu state yet, so the sim runs every fixed step.
        Sim.Step(dt, new SimInput
        {
            KeyLeft = Input.KeyLeftDown,
            KeyRight = Input.KeyRightDown,
            KeyUp = Input.KeyUpDown,
            StickSpin = Input.SpinValue,
            StickThrust = Input.ThrustValue,
            Fire = Input.Fired(InputAction.Fire),
            AddBlackHole = Input.Fired(InputAction.AddBlackHole),
            RemoveBlackHole = Input.Fired(InputAction.RemoveBlackHole),
            AsteroidTargetUp = Input.Fired(InputAction.AsteroidTargetUp),
            AsteroidTargetDown = Input.Fired(InputAction.AsteroidTargetDown),
            AsteroidTargetZero = Input.Fired(InputAction.AsteroidTargetZero),
            DetonateAll = Input.Fired(InputAction.DetonateAll),
            ToggleControlAssist = Input.Fired(InputAction.ToggleControlAssist),
        });
    }
}
