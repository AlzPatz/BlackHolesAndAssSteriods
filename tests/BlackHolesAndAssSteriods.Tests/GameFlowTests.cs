using GameTest;
using Game = global::GravityWell.GravityWell;

namespace BlackHolesAndAssSteriods.Tests;

/// <summary>Menu, music, exit and sound-trigger flow, with a recording backend and fake input.</summary>
public class GameFlowTests
{
    private const float Dt = 1f / 60f;

    private static (Game game, RecordingSoundBackend backend, FakeInputSource src) NewGame()
    {
        var backend = new RecordingSoundBackend();
        var game = new Game(seed: 1, soundFactory: () => backend, baseDir: "base");
        return (game, backend, new FakeInputSource());
    }

    // Enter, then release: the Enter step leaves the menu without stepping the sim;
    // the release step is the first play step.
    private static void StartPlay(Game game, FakeInputSource src)
    {
        src.Clear();
        src.Keys.Add(Key.Enter);
        game.Tick(Dt, src);
        src.Clear();
        game.Tick(Dt, src);
        Assert.False(game.Menu);
    }

    private static int Count(List<string> cues, string name) => cues.Count(c => c == name);

    [Fact]
    public void StartsOnMenuWithOnlyIntroMusic()
    {
        var (game, backend, _) = NewGame();
        Assert.True(game.Menu);
        Assert.Equal(new[] { "IM" }, backend.Played);
        Assert.Empty(backend.Stopped);
    }

    [Fact]
    public void StartInMenuFalseSkipsMenuAndIntro()
    {
        var backend = new RecordingSoundBackend();
        var game = new Game(seed: 1, soundFactory: () => backend, baseDir: "base", startInMenu: false);
        Assert.False(game.Menu);
        Assert.Empty(backend.Played);
    }

    [Fact]
    public void MenuDoesNotStepSim()
    {
        var (game, _, src) = NewGame();
        src.Keys.Add(Key.Left);
        src.Keys.Add(Key.Space);
        for (int i = 0; i < 30; i++) game.Tick(Dt, src);

        Assert.True(game.Menu);
        Assert.Empty(game.Sim.AsteroidList);
        Assert.Empty(game.Sim.BulletList);
        Assert.Empty(game.Sim.MiniRockList);
        Assert.Equal(0f, game.Sim.RotationSpeed);
    }

    [Fact]
    public void EnterStopsIntroStartsBackgroundAndLeavesMenu()
    {
        var (game, backend, src) = NewGame();
        src.Keys.Add(Key.Enter);
        game.Tick(Dt, src);

        Assert.False(game.Menu);
        Assert.Contains("IM", backend.Stopped);
        Assert.Equal(new[] { "IM", "BG" }, backend.Played);
        Assert.Empty(game.Sim.AsteroidList); // the Enter step itself doesn't step the sim

        src.Clear();
        game.Tick(Dt, src);
        Assert.Single(game.Sim.AsteroidList); // first play step spawns one asteroid
    }

    [Fact]
    public void PadStartAlsoLeavesMenu()
    {
        var (game, backend, src) = NewGame();
        src.Buttons.Add(PadButton.Start);
        game.Tick(Dt, src);

        Assert.False(game.Menu);
        Assert.Equal(new[] { "IM", "BG" }, backend.Played);
    }

    [Fact]
    public void EscOnMenuExitsWithoutException()
    {
        var (game, backend, src) = NewGame();
        src.Keys.Add(Key.Escape);

        var ex = Record.Exception(() => game.Tick(Dt, src));

        Assert.Null(ex);
        Assert.True(game.ExitRequested);
        Assert.Contains("IM", backend.Stopped);
        Assert.DoesNotContain("BG", backend.Played);
    }

    [Fact]
    public void PadBackOnMenuExits()
    {
        var (game, _, src) = NewGame();
        src.Buttons.Add(PadButton.Back);
        Assert.Null(Record.Exception(() => game.Tick(Dt, src)));
        Assert.True(game.ExitRequested);
    }

    [Fact]
    public void EscInPlayExitsAndStopsMusic()
    {
        var (game, backend, src) = NewGame();
        StartPlay(game, src);
        backend.Stopped.Clear();

        src.Keys.Add(Key.Escape);
        game.Tick(Dt, src);

        Assert.True(game.ExitRequested);
        Assert.Contains("BG", backend.Stopped);
    }

    [Fact]
    public void KeyboardShotPlaysOneFire2()
    {
        var (game, backend, src) = NewGame();
        StartPlay(game, src);
        backend.Played.Clear();

        src.Keys.Add(Key.Space);
        int before = game.Sim.BulletList.Count;
        bool shot = false;
        for (int i = 0; i < 20 && !shot; i++)
        {
            game.Tick(Dt, src);
            shot = game.Sim.BulletList.Count > before;
        }

        Assert.True(shot);
        Assert.Equal(1, Count(backend.Played, "fire2"));
    }

    [Fact]
    public void PadAShotIsSilent()
    {
        var (game, backend, src) = NewGame();
        StartPlay(game, src);
        backend.Played.Clear();

        src.Buttons.Add(PadButton.A);
        int before = game.Sim.BulletList.Count;
        bool shot = false;
        for (int i = 0; i < 20 && !shot; i++)
        {
            game.Tick(Dt, src);
            shot = game.Sim.BulletList.Count > before;
        }

        Assert.True(shot);
        Assert.Equal(0, Count(backend.Played, "fire2"));
    }

    [Fact]
    public void HoldingUpPlaysOneLoopingThrusterVoiceAndReleaseStopsIt()
    {
        var (game, backend, src) = NewGame();
        StartPlay(game, src);

        src.Keys.Add(Key.Up);
        for (int i = 0; i < 60; i++) game.Tick(Dt, src);

        Assert.Equal(1, Count(backend.Played, "thrusters"));
        Assert.True(Assert.Single(backend.Loads, l => l.Name == "thrusters").Loop);
        Assert.DoesNotContain("thrusters", backend.Stopped);

        src.Keys.Remove(Key.Up);
        game.Tick(Dt, src);
        Assert.Contains("thrusters", backend.Stopped);
        Assert.Equal(1, Count(backend.Played, "thrusters"));
    }

    [Fact]
    public void StickThrustIsSilent()
    {
        var (game, backend, src) = NewGame();
        StartPlay(game, src);

        src.LeftStickY = 0.9f;
        for (int i = 0; i < 60; i++) game.Tick(Dt, src);

        Assert.True(game.Sim.boolEngines); // the stick really thrusts
        Assert.Equal(0, Count(backend.Played, "thrusters"));
    }

    [Fact]
    public void BulletKillPlaysExplosionOnce()
    {
        var (game, backend, src) = NewGame();
        StartPlay(game, src);
        var sim = game.Sim;

        sim.BlackHoleList.Clear();
        sim.AsteroidList.Clear();
        sim.AsteroidList.Add(new Asteroid(300, 300, 0, 0, 60, 0, 1));
        sim.NumberOfAsteroids = sim.AsteroidList.Count; // nothing spawns
        sim.BulletList.Add(new Bullet(300, 300, 0, 0, 0));
        backend.Played.Clear();

        game.Tick(Dt, src);

        Assert.Equal(1, Count(backend.Played, "explosion"));
        Assert.Equal(0, Count(backend.Played, "exphitast"));
    }

    [Fact]
    public void HoleCapturePlaysExphitastOnce()
    {
        var (game, backend, src) = NewGame();
        StartPlay(game, src);
        var sim = game.Sim;

        // Start hole at (512,384), D75; distance 30 is inside the capture sphere (see CollisionTests).
        Assert.Single(sim.BlackHoleList);
        sim.AsteroidList.Clear();
        sim.AsteroidList.Add(new Asteroid(542, 384, 0, 0, 40, 0, 1));
        sim.NumberOfAsteroids = sim.AsteroidList.Count;
        backend.Played.Clear();

        game.Tick(Dt, src);

        Assert.Equal(1, Count(backend.Played, "exphitast"));
        Assert.Equal(0, Count(backend.Played, "explosion"));
    }

    [Fact]
    public void SilentBackendStillPlaysThroughFlow()
    {
        var game = new Game(seed: 1, soundFactory: () => throw new Exception("no device"), baseDir: "base");
        var src = new FakeInputSource();
        var ex = Record.Exception(() =>
        {
            StartPlay(game, src);
            src.Keys.Add(Key.Up);
            src.Keys.Add(Key.Space);
            for (int i = 0; i < 30; i++) game.Tick(Dt, src);
            src.Clear();
            src.Keys.Add(Key.Escape);
            game.Tick(Dt, src);
        });
        Assert.Null(ex);
        Assert.True(game.ExitRequested);
    }
}
