using System.Numerics;
using GameTest;

namespace BlackHolesAndAssSteriods.Tests;

public class RadialBlurTests
{
    // 1e-6: the ticket's tolerance. The float reference differs from the double formula below by
    // float rounding only (~1e-7 near u = 1).
    private const double Tol = 1e-6;

    private const string TextureLine = "layout(set = 0, binding = 0) uniform texture2D Texture_Texture;";
    private const string SamplerLine = "layout(set = 0, binding = 1) uniform sampler Sampler_Texture;";

    [Fact]
    public void SampleCoordsMatchFxFormulaAtU1()
    {
        var taps = RadialBlur.SampleCoords(new Vector2(1f, 0.5f));

        Assert.Equal(16, taps.Length);
        for (int i = 0; i < 16; i++)
        {
            // legacy/RadialBlur.fx 9-14 written out: (uv - 0.5) * (1.0 + (-0.08) * (i / 15.0)) + 0.5.
            double scale = 1.0 + (-0.08) * (i / 15.0);
            double u = (1.0 - 0.5) * scale + 0.5;
            double v = (0.5 - 0.5) * scale + 0.5;
            Assert.InRange(taps[i].X, u - Tol, u + Tol);
            Assert.InRange(taps[i].Y, v - Tol, v + Tol);
        }

        Assert.InRange(taps[0].X, 1.0 - Tol, 1.0 + Tol);
        Assert.InRange(taps[15].X, 0.96 - Tol, 0.96 + Tol);
        Assert.InRange(taps[15].Y, 0.5 - Tol, 0.5 + Tol);
    }

    // Yak2D 1.3.0 loads embedded shaders as "<assembly name>.Shaders.<name>.glsl". With RootNamespace
    // GravityWell, MSBuild's default name was GravityWell.Shaders.RadialBlurFragment.glsl and startup
    // crashed ("Fragment Shader: RadialBlurFragment failed to Load"); the csproj sets LogicalName.
    private const string ShaderResourceName = "GameTest.Shaders.RadialBlurFragment.glsl";

    [Fact]
    public void EmbeddedShaderResourceNameMatchesYak2DLookup()
    {
        var asm = typeof(global::GravityWell.GravityWell).Assembly;

        Assert.Contains(ShaderResourceName, asm.GetManifestResourceNames());
        Assert.Equal(asm.GetName().Name + ".Shaders." + RadialBlur.ShaderName + ".glsl", ShaderResourceName);
    }

    [Fact]
    public void EmbeddedShaderDeclaresTextureAtBinding0BeforeSamplerAtBinding1()
    {
        var asm = typeof(global::GravityWell.GravityWell).Assembly;
        var name = ShaderResourceName;

        string src;
        using (var stream = asm.GetManifestResourceStream(name)!)
        using (var reader = new StreamReader(stream))
            src = reader.ReadToEnd();

        Assert.StartsWith("#version 450", src);
        int tex = src.IndexOf(TextureLine, StringComparison.Ordinal);
        int smp = src.IndexOf(SamplerLine, StringComparison.Ordinal);
        Assert.True(tex >= 0, "binding 0 Texture_Texture line missing");
        Assert.True(smp >= 0, "binding 1 Sampler_Texture line missing");
        Assert.True(tex < smp, "texture must be declared before the sampler");
    }
}
