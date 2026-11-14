using GameTest;

namespace BlackHolesAndAssSteriods.Tests;

public class TextureTableTests
{
    private static string OutputTexturesDir => Path.Combine(AppContext.BaseDirectory, "assets", "textures");

    [Fact]
    public void ListsExactlyTheFiftyFiveDrawnTextures()
    {
        Assert.Equal(55, TextureTable.Names.Count);
        Assert.Equal(55, TextureTable.Names.Distinct().Count());
        foreach (var n in new[] { "Ship", "EngineFire1", "EngineFire6", "Asteroid", "Asteroid2", "Asteroid3",
                                  "AstExp1", "AstExp27", "BlackHole0", "BlackHole6", "MinRock", "Bullet1",
                                  "Bullet6", "BulletEnd1", "BulletEnd2", "Neb", "menu" })
            Assert.Contains(n, TextureTable.Names);
        Assert.DoesNotContain(TextureTable.Names, n => n.StartsWith("Bum"));
        Assert.DoesNotContain("BackGroundTester", TextureTable.Names);
        Assert.DoesNotContain("UfOBasic3", TextureTable.Names);
        Assert.DoesNotContain("GameThumbnail", TextureTable.Names);
        Assert.DoesNotContain("bhas", TextureTable.Names);
        Assert.DoesNotContain("Ship_bmp_unused", TextureTable.Names);
    }

    [Fact]
    public void ResolvesAllFromOutputFolder()
    {
        var paths = TextureTable.ResolvePaths(OutputTexturesDir);
        Assert.Equal(55, paths.Count);
        foreach (var name in TextureTable.Names)
        {
            Assert.EndsWith(name + ".png", paths[name]);
            Assert.True(File.Exists(paths[name]));
        }
    }

    [Fact]
    public void MissingPngThrowsNamingFile()
    {
        var dir = Path.Combine(Path.GetTempPath(), "bhas-tex-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var ex = Assert.Throws<FileNotFoundException>(() => TextureTable.ResolvePaths(dir));
            Assert.Contains("Ship.png", ex.Message);
            Assert.EndsWith("Ship.png", ex.FileName);
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    [Fact]
    public void ShipPngIs614By629()
    {
        var size = TextureTable.ReadPngSize(Path.Combine(OutputTexturesDir, "Ship.png"));
        Assert.Equal(614f, size.X);
        Assert.Equal(629f, size.Y);
    }
}
