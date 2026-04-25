using FluentAssertions;
using ItemRenamer.Renaming;
using Xunit;

namespace ItemRenamer.Tests;

public class GlobMatcherTests
{
    [Fact]
    public void LiteralOnly_MatchesExact()
    {
        var m = new GlobMatcher("Iron Sword");
        m.TryMatch("Iron Sword", out var caps).Should().BeTrue();
        caps.Should().BeEmpty();
    }

    [Fact]
    public void LiteralOnly_DoesNotMatchSubstring()
    {
        var m = new GlobMatcher("Sword");
        m.TryMatch("Iron Sword", out _).Should().BeFalse();
    }

    [Fact]
    public void TrailingWildcard_CapturesSuffix()
    {
        var m = new GlobMatcher("DD - *");
        m.TryMatch("DD - Sword of Doom", out var caps).Should().BeTrue();
        caps.Should().Equal("Sword of Doom");
    }

    [Fact]
    public void LeadingWildcard_CapturesPrefix()
    {
        var m = new GlobMatcher("* of Doom");
        m.TryMatch("DD - Sword of Doom", out var caps).Should().BeTrue();
        caps.Should().Equal("DD - Sword");
    }

    [Fact]
    public void MiddleWildcard_CapturesMiddle()
    {
        var m = new GlobMatcher("the * of fools");
        m.TryMatch("the king of fools", out var caps).Should().BeTrue();
        caps.Should().Equal("king");
    }

    [Fact]
    public void MultipleWildcards_CaptureInOrder()
    {
        var m = new GlobMatcher("* of *");
        m.TryMatch("Sword of Doom", out var caps).Should().BeTrue();
        caps.Should().Equal("Sword", "Doom");
    }

    [Fact]
    public void Wildcard_MatchesEmpty()
    {
        var m = new GlobMatcher("DD - *");
        m.TryMatch("DD - ", out var caps).Should().BeTrue();
        caps.Should().Equal("");
    }

    [Fact]
    public void IsCaseSensitive()
    {
        var m = new GlobMatcher("My Cool Sword");
        m.TryMatch("my cool sword", out _).Should().BeFalse();
        m.TryMatch("My Cool Sword", out _).Should().BeTrue();
    }

    [Fact]
    public void EscapesRegexMetacharacters()
    {
        var m = new GlobMatcher("(test).+");
        m.TryMatch("(test).+", out _).Should().BeTrue();
        m.TryMatch("ttest", out _).Should().BeFalse();
    }

    [Fact]
    public void CaptureCount_ReflectsNumberOfStars()
    {
        new GlobMatcher("plain").CaptureCount.Should().Be(0);
        new GlobMatcher("a*b").CaptureCount.Should().Be(1);
        new GlobMatcher("*a*b*").CaptureCount.Should().Be(3);
    }
}
