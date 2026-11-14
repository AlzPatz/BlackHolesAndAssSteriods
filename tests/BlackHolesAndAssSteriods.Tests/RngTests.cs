using Game = global::GravityWell.GravityWell;

namespace BlackHolesAndAssSteriods.Tests;

public class RngTests
{
    [Fact]
    public void SameSeedGivesSameFirstTenDraws()
    {
        var a = new Game(seed: 1234);
        var b = new Game(seed: 1234);

        var drawsA = Enumerable.Range(0, 10).Select(_ => a.Random.Next()).ToArray();
        var drawsB = Enumerable.Range(0, 10).Select(_ => b.Random.Next()).ToArray();

        Assert.Equal(drawsA, drawsB);
    }

    [Fact]
    public void GameOwnsOneRandomInstance()
    {
        var g = new Game(seed: 1);
        Assert.Same(g.Random, g.Random);
    }
}
