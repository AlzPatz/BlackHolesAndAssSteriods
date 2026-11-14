using GameTest;
using Game = global::GravityWell.GravityWell;

namespace BlackHolesAndAssSteriods.Tests;

public class GameLoopTests
{
    [Fact]
    public void TickRunsOneInputStepPerFixedStep()
    {
        var game = new Game(seed: 1);
        var src = new FakeInputSource();
        Assert.Equal(6, game.Tick(0.1f, src));
        Assert.Equal(0, game.Tick(0f, src));
    }

    [Fact]
    public void EscapeRequestsExit()
    {
        var game = new Game(seed: 1);
        var src = new FakeInputSource();
        game.Tick(1f / 60f, src);
        Assert.False(game.ExitRequested);

        src.Keys.Add(Key.Escape);
        game.Tick(1f / 60f, src);
        Assert.True(game.ExitRequested);
    }

    [Fact]
    public void F11RequestsOneFullscreenToggle()
    {
        var game = new Game(seed: 1);
        var src = new FakeInputSource();
        src.Keys.Add(Key.F11);
        game.Tick(1f / 60f, src);
        Assert.True(game.FullscreenToggleRequested);

        game.AcknowledgeFullscreenToggle();
        game.Tick(0.1f, src); // still held: no new toggle
        Assert.False(game.FullscreenToggleRequested);
    }

    [Fact]
    public void GameRunsWithSilentSoundWhenBackendThrows()
    {
        var game = new Game(seed: 1, soundFactory: () => throw new Exception("no device"));
        Assert.IsType<SilentSoundBackend>(game.Sound!.Backend);
    }

    [Theory]
    [InlineData(1024, 768, 0, 0, 1024, 768)]
    [InlineData(2048, 768, 512, 0, 1024, 768)]
    [InlineData(1024, 1536, 0, 384, 1024, 768)]
    [InlineData(1920, 1080, 240, 0, 1440, 1080)]
    public void LetterboxKeepsAspectAndCentres(int w, int h, int x, int y, int rw, int rh)
    {
        Assert.Equal(new LetterboxRect(x, y, rw, rh), Letterbox.Compute(w, h));
    }
}
