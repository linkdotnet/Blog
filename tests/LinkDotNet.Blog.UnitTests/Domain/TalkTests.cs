using System;
using LinkDotNet.Blog.Domain;

namespace LinkDotNet.Blog.UnitTests.Domain;

public class TalkTests
{
    [Fact]
    public void CreateTalkWithTrimmedWhiteSpaces()
    {
        var talk = Talk.Create(" title ", " place ", " desc ", new DateTime(2022, 10, 2));

        talk.PresentationTitle.ShouldBe("title");
        talk.Place.ShouldBe("place");
        talk.Description.ShouldBe("desc");
        talk.PublishedDate.ShouldBe(new DateTime(2022, 10, 2));
    }

    [Theory]
    [InlineData(null, "place", "desc")]
    [InlineData("", "place", "desc")]
    [InlineData(" ", "place", "desc")]
    [InlineData("title", null, "desc")]
    [InlineData("title", "", "desc")]
    [InlineData("title", " ", "desc")]
    [InlineData("title", "place", null)]
    [InlineData("title", "place", "")]
    [InlineData("title", "place", " ")]
    public void TalkWithInvalidInvariantShouldNotBeCreated(string? title, string? place, string? desc)
    {
        Action act = () => Talk.Create(title!, place!, desc!, DateTime.MinValue);

        act.ShouldThrow<Exception>();
    }

    [Fact]
    public void UpdateTalkWithTrimmedWhiteSpaces()
    {
        var talk = Talk.Create("title", "place", "desc", new DateTime(2022, 10, 2));

        talk.Update(" new title ", " new place ", " new desc ", new DateTime(2023, 1, 1));

        talk.PresentationTitle.ShouldBe("new title");
        talk.Place.ShouldBe("new place");
        talk.Description.ShouldBe("new desc");
        talk.PublishedDate.ShouldBe(new DateTime(2023, 1, 1));
    }

    [Fact]
    public void InvalidUpdateShouldLeaveTalkUnchanged()
    {
        var talk = Talk.Create("title", "place", "desc", new DateTime(2022, 10, 2));

        Action act = () => talk.Update("new title", "new place", " ", new DateTime(2023, 1, 1));

        act.ShouldThrow<ArgumentException>();
        talk.PresentationTitle.ShouldBe("title");
        talk.Place.ShouldBe("place");
    }
}
