using Mediaspot.Domain.Common;
using Mediaspot.Domain.Titles.Events;

namespace Mediaspot.Domain.Titles;

public sealed class Title : AggregateRoot
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime ReleaseDate { get; private set; }
    public TitleType Type { get; private set; }

    private Title() 
    { 
        Name = string.Empty; 
        Description = string.Empty; 
    }

    public Title(string name, string description, DateTime releaseDate, TitleType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        Name = name;
        Description = description;
        ReleaseDate = releaseDate;
        Type = type;

        Raise(new TitleCreated(Id));
    }

    public void UpdateDetails(string name, string description, DateTime releaseDate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        Name = name;
        Description = description;
        ReleaseDate = releaseDate;

        Raise(new TitleUpdated(Id));
    }
}

public enum TitleType
{
    Movie,
    Series
}
