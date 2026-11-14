using Yak2D;

namespace GameTest;

/// <summary>
/// The only file that touches Yak2D: window, 1024x768 virtual surface letterboxed into the
/// window, and the adapter from Yak2D input to <see cref="IInputSource"/>.
/// </summary>
internal sealed class YakHost : IApplication
{
    public const string WindowTitle = "Black Holes And Ass Steriods";

    private readonly global::GravityWell.GravityWell _game;
    private readonly Yak2DInputSource _input = new();

    private IRenderTarget? _surface;
    private IViewport? _viewport;
    private int _lastWindowWidth = -1;
    private int _lastWindowHeight = -1;
    private bool _fullscreen;

    private readonly bool _spriteTest;
    private readonly Dictionary<string, ITexture> _textures = new();
    private SpriteLayer? _sprites;
    private IDrawStage? _drawStage;
    private ICamera2D? _camera;

    private YakHost(global::GravityWell.GravityWell game, bool spriteTest)
    {
        _game = game;
        _spriteTest = spriteTest;
    }

    public static void Run(global::GravityWell.GravityWell game, bool spriteTest) =>
        Launcher.Run(new YakHost(game, spriteTest));

    public StartupConfig Configure()
    {
        return new StartupConfig
        {
            PreferredGraphicsApi = GraphicsApi.SystemDefault,
            WindowState = DisplayState.Normal,
            WindowPositionX = 100,
            WindowPositionY = 100,
            WindowWidth = Letterbox.VirtualWidth,
            WindowHeight = Letterbox.VirtualHeight,
            WindowIsResizable = true,
            WindowTitle = WindowTitle,
            SyncToVerticalBlank = true,
            // Yak2D calls Update once per frame with the real elapsed time;
            // FixedStepClock turns that into fixed 1/60 s steps.
            UpdatePeriodType = UpdatePeriod.Variable,
            ProcessFractionalUpdatesBeforeDraw = false,
            FixedOrSmallestUpdateTimeStepInSeconds = FixedStepClock.StepSeconds,
            RequireAtleastOneUpdatePerDraw = true,
            FpsCalculationUpdatePeriod = 1.0f,
            TextureFolderRootName = "assets",
            FontFolder = "fonts",
        };
    }

    public void OnStartup() { }

    public bool CreateResources(IServices yak)
    {
        _surface = yak.Surfaces.CreateRenderTarget(Letterbox.VirtualWidth, Letterbox.VirtualHeight);
        _lastWindowWidth = -1;
        _lastWindowHeight = -1;
        _viewport = null;

        // Throws FileNotFoundException naming the missing PNG: startup fails loudly.
        var paths = TextureTable.ResolvePaths(Path.Combine(AppContext.BaseDirectory, "assets", "textures"));
        var sizes = new Dictionary<string, System.Numerics.Vector2>(paths.Count);
        _textures.Clear();
        foreach (var (name, path) in paths)
        {
            // Plain loader: no flip, no premultiply (Yak2D 1.3.0 loads the right way up).
            using (var stream = File.OpenRead(path))
                _textures[name] = yak.Surfaces.LoadTexture(stream, SamplerType.Linear, false);
            sizes[name] = TextureTable.ReadPngSize(path);
        }
        _sprites = new SpriteLayer(sizes);

        // BlendState.Alpha: non-premultiplied SrcAlpha / InvSrcAlpha, as XNA 2's SpriteBlendMode.AlphaBlend.
        _drawStage = yak.Stages.CreateDrawStage(true, BlendState.Alpha);
        _camera = yak.Cameras.CreateCamera2D(Letterbox.VirtualWidth, Letterbox.VirtualHeight, 1f);
        return true;
    }

    public bool Update(IServices yak, float timeSinceLastUpdateSeconds)
    {
        _input.Refresh(yak.Input);
        _game.Tick(timeSinceLastUpdateSeconds, _input);
        _game.Sound?.Update();

        if (_game.FullscreenToggleRequested)
        {
            _fullscreen = !_fullscreen;
            yak.Display.SetDisplayState(_fullscreen ? DisplayState.BorderlessFullScreen : DisplayState.Normal);
            _game.AcknowledgeFullscreenToggle();
        }

        UpdateViewport(yak);

        // Returning false asks Yak2D to shut down.
        return !_game.ExitRequested;
    }

    public void PreDrawing(IServices yak, float timeSinceLastDrawSeconds, float timeSinceLastUpdateSeconds) { }

    public void Drawing(IDrawing drawing, IFps fps, IInput input, ICoordinateTransforms transforms,
                        float timeSinceLastDrawSeconds, float timeSinceLastUpdateSeconds)
    {
        if (_sprites == null || _drawStage == null) return;

        _sprites.BeginFrame();
        if (_spriteTest) SpriteTestScene.Draw(_sprites);

        // Position is the quad centre in screen space (centre origin, y up; provisional, see SpriteMath.XnaToYak).
        foreach (var q in _sprites.Quads)
        {
            drawing.Helpers.DrawTexturedQuad(_drawStage, CoordinateSpace.Screen, _textures[q.Texture], q.Tint,
                q.CentreYak, q.Width, q.Height, q.Depth, q.Layer, q.Rotation,
                0f, 0f, 1f, 1f, TextureCoordinateMode.None);
        }
    }

    public void Rendering(IRenderQueue queue, IRenderTarget windowRenderTarget)
    {
        if (_surface == null) return;

        queue.ClearColour(_surface, Colour.Black);
        if (_drawStage != null && _camera != null) queue.Draw(_drawStage, _camera, _surface);

        // Black bars, then the virtual surface scaled into the centred viewport.
        queue.ClearColour(windowRenderTarget, Colour.Black);
        if (_viewport != null) queue.SetViewport(_viewport);
        queue.Copy(_surface, windowRenderTarget);
        queue.RemoveViewport();
    }

    public void Shutdown()
    {
        _game.Sound?.Dispose();
    }

    public void ProcessMessage(FrameworkMessage msg, IServices yak) { }

    private void UpdateViewport(IServices yak)
    {
        int w = (int)yak.Display.WindowResolutionWidth;
        int h = (int)yak.Display.WindowResolutionHeight;
        if (w <= 0 || h <= 0)
        {
            w = Letterbox.VirtualWidth;
            h = Letterbox.VirtualHeight;
        }
        if (w == _lastWindowWidth && h == _lastWindowHeight) return;
        _lastWindowWidth = w;
        _lastWindowHeight = h;

        var r = Letterbox.Compute(w, h);
        _viewport = r.Width > 0 && r.Height > 0
            ? yak.Stages.CreateViewport((uint)r.X, (uint)r.Y, (uint)r.Width, (uint)r.Height)
            : null;
    }

    /// <summary>Maps our keys and pad buttons to Yak2D's, reading the first connected gamepad.</summary>
    private sealed class Yak2DInputSource : IInputSource
    {
        private IInput? _input;
        private int? _pad;

        public float LeftStickX { get; private set; }
        public float LeftStickY { get; private set; }

        public void Refresh(IInput input)
        {
            _input = input;
            _pad = null;
            foreach (var id in input.ConnectedGamepadIds())
            {
                _pad = id;
                break;
            }

            if (_pad is int p)
            {
                LeftStickX = input.GamepadAxisValue(p, GamepadAxis.LeftX);
                // SDL reports stick Y down-positive; the game uses XNA's up-positive.
                // Provisional: verify the sign against a real pad.
                LeftStickY = -input.GamepadAxisValue(p, GamepadAxis.LeftY);
            }
            else
            {
                LeftStickX = 0f;
                LeftStickY = 0f;
            }
        }

        public bool IsKeyDown(Key k) => _input != null && _input.IsKeyCurrentlyPressed(Map(k));

        public bool IsPadButtonDown(PadButton b) =>
            _input != null && _pad is int p && _input.IsGamepadButtonCurrentlyPressed(p, Map(b));

        private static KeyCode Map(Key k) => k switch
        {
            Key.Enter => KeyCode.Enter,
            Key.Escape => KeyCode.Escape,
            Key.Left => KeyCode.Left,
            Key.Right => KeyCode.Right,
            Key.Up => KeyCode.Up,
            Key.Space => KeyCode.Space,
            Key.OemPlus => KeyCode.Plus,
            Key.OemMinus => KeyCode.Minus,
            Key.PageUp => KeyCode.PageUp,
            Key.PageDown => KeyCode.PageDown,
            Key.Home => KeyCode.Home,
            Key.End => KeyCode.End,
            Key.F1 => KeyCode.F1,
            Key.F2 => KeyCode.F2,
            Key.F3 => KeyCode.F3,
            Key.F11 => KeyCode.F11,
            Key.LeftAlt => KeyCode.AltLeft,
            Key.RightAlt => KeyCode.AltRight,
            _ => throw new ArgumentOutOfRangeException(nameof(k), k, null),
        };

        private static GamepadButton Map(PadButton b) => b switch
        {
            PadButton.Start => GamepadButton.Start,
            PadButton.Back => GamepadButton.Back,
            PadButton.A => GamepadButton.A,
            PadButton.Y => GamepadButton.Y,
            PadButton.DPadUp => GamepadButton.DPadUp,
            PadButton.DPadDown => GamepadButton.DPadDown,
            PadButton.DPadLeft => GamepadButton.DPadLeft,
            PadButton.DPadRight => GamepadButton.DPadRight,
            PadButton.LeftStick => GamepadButton.LeftStick,
            PadButton.RightStick => GamepadButton.RightStick,
            _ => throw new ArgumentOutOfRangeException(nameof(b), b, null),
        };
    }
}
