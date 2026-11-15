using GameTest;

namespace GravityWell;

/// <summary>
/// The game. A plain class with no window or audio dependency so tests can build it;
/// YakHost drives it. Starts on the menu; Enter goes into play; there is no way back.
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

    /// <summary>On the menu screen (118): only menu art is drawn and the sim doesn't step.</summary>
    public bool Menu { get; private set; }

    // The single looping thrusters voice is running (started on keyboard Up down, stopped on up).
    private bool _thrustersOn;

    public GravityWell(int? seed = null, Func<ISoundBackend>? soundFactory = null, string? baseDir = null,
                       bool startInMenu = true)
    {
        Random = seed is int s ? new Random(s) : new Random();
        Sim = new Simulation(Random);
        if (soundFactory != null)
            Sound = SoundManager.Create(soundFactory, baseDir ?? AppContext.BaseDirectory);

        // Start on the menu with the intro cue looping (428-429).
        Menu = startInMenu;
        if (Menu) Sound?.Play("IM");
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
        // Esc / Back exits from the menu and from play (770, 779-783, 862-866). The original
        // stopped BackgroundMusic here, which is still null on the menu (781); stop everything instead.
        if (Input.Fired(InputAction.Exit))
        {
            Sound?.StopAll();
            _thrustersOn = false;
            ExitRequested = true;
            return;
        }
        if (Input.Fired(InputAction.ToggleFullscreen)) FullscreenToggleRequested = true;
        if (Input.Fired(InputAction.ToggleNebula)) DisplayBackground = !DisplayBackground;

        if (Menu)
        {
            // Enter / pad Start: intro off, background music on, into play (785-791).
            if (Input.Fired(InputAction.Start))
            {
                Sound?.Stop("IM");
                Sound?.Play("BG");
                Menu = false;
            }
            return; // the sim doesn't step on the menu, including the Enter step
        }

        Sim.Step(dt, new SimInput
        {
            KeyLeft = Input.KeyLeftDown,
            KeyRight = Input.KeyRightDown,
            KeyUp = Input.KeyUpDown,
            StickSpin = Input.SpinValue,
            StickThrust = Input.ThrustValue,
            Fire = Input.Fired(InputAction.Fire),
            KeyFire = Input.KeyFireDown,
            AddBlackHole = Input.Fired(InputAction.AddBlackHole),
            RemoveBlackHole = Input.Fired(InputAction.RemoveBlackHole),
            AsteroidTargetUp = Input.Fired(InputAction.AsteroidTargetUp),
            AsteroidTargetDown = Input.Fired(InputAction.AsteroidTargetDown),
            AsteroidTargetZero = Input.Fired(InputAction.AsteroidTargetZero),
            DetonateAll = Input.Fired(InputAction.DetonateAll),
            ToggleControlAssist = Input.Fired(InputAction.ToggleControlAssist),
        });

        // Thrusters: keyboard Up only (1216; pad thrust is silent). The original re-cued it every
        // update; the port runs one looping voice from Up down to Up up.
        if (Input.KeyUpDown && !_thrustersOn)
        {
            Sound?.Play("thrusters");
            _thrustersOn = true;
        }
        else if (!Input.KeyUpDown && _thrustersOn)
        {
            Sound?.Stop("thrusters");
            _thrustersOn = false;
        }

        foreach (var cue in Sim.SoundEvents) Sound?.Play(cue);
    }
}
