using FluentAssertions;
using ItemRenamer.Renaming;
using Xunit;

namespace ItemRenamer.Tests;

public class PluginFilterTests
{
    [Fact]
    public void EmptyList_MatchesAll()
    {
        var f = new PluginFilter(new string[0]);
        f.MatchesAll.Should().BeTrue();
        f.IsMatch("Skyrim.esm").Should().BeTrue();
        f.IsMatch("AnyMod.esp").Should().BeTrue();
    }

    [Fact]
    public void ExactName_MatchesOnlyThatPlugin()
    {
        var f = new PluginFilter(new[] { "Skyrim.esm" });
        f.IsMatch("Skyrim.esm").Should().BeTrue();
        f.IsMatch("Update.esm").Should().BeFalse();
    }

    [Fact]
    public void ExtensionGlob_MatchesByExtension()
    {
        var f = new PluginFilter(new[] { "*.esp" });
        f.IsMatch("MyMod.esp").Should().BeTrue();
        f.IsMatch("MyMod.esm").Should().BeFalse();
        f.IsMatch("MyMod.esl").Should().BeFalse();
    }

    [Fact]
    public void SubstringGlob_MatchesByContains()
    {
        var f = new PluginFilter(new[] { "*Patch*" });
        f.IsMatch("MyAwesomePatch.esp").Should().BeTrue();
        f.IsMatch("PatchOfNothing.esp").Should().BeTrue();
        f.IsMatch("Skyrim.esm").Should().BeFalse();
    }

    [Fact]
    public void MultiplePatterns_AnyMatchSucceeds()
    {
        var f = new PluginFilter(new[] { "Skyrim.esm", "*.esl" });
        f.IsMatch("Skyrim.esm").Should().BeTrue();
        f.IsMatch("LightMod.esl").Should().BeTrue();
        f.IsMatch("Random.esp").Should().BeFalse();
    }

    [Fact]
    public void IsCaseSensitive()
    {
        var f = new PluginFilter(new[] { "Skyrim.esm" });
        f.IsMatch("skyrim.esm").Should().BeFalse();
    }

    [Fact]
    public void EmptyPatterns_AreIgnored()
    {
        var f = new PluginFilter(new[] { "", "  ", "Skyrim.esm" });
        f.MatchesAll.Should().BeFalse();
        f.IsMatch("Skyrim.esm").Should().BeTrue();
        f.IsMatch("Other.esp").Should().BeFalse();
    }
}
