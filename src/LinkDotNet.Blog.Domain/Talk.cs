using System;

namespace LinkDotNet.Blog.Domain;

public sealed class Talk : Entity
{
    public string PresentationTitle { get; private set; } = default!;

    public string Place { get; private set; } = default!;

    public string Description { get; private set; } = default!;

    public DateTime PublishedDate { get; private set; }

    public static Talk Create(string presentationTitle, string place, string description, DateTime publishedDate)
    {
        var talk = new Talk();
        talk.Update(presentationTitle, place, description, publishedDate);
        return talk;
    }

    public void Update(string presentationTitle, string place, string description, DateTime publishedDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(presentationTitle);
        ArgumentException.ThrowIfNullOrWhiteSpace(place);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        PresentationTitle = presentationTitle.Trim();
        Place = place.Trim();
        Description = description.Trim();
        PublishedDate = publishedDate;
    }
}
