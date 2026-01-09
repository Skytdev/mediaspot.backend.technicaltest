using Mediaspot.Domain.Titles;
using Mediaspot.Domain.Titles.Events;
using Shouldly;

namespace Mediaspot.UnitTests;

public class TitleTests
{
    [Fact]
    public void Constructor_Should_Set_Properties_And_Raise_TitleCreated()
    {
        var name = "The Matrix";
        var description = "A sci-fi movie";
        var releaseDate = new DateTime(1999, 3, 31);
        var type = TitleType.Movie;

        var title = new Title(name, description, releaseDate, type);

        title.Name.ShouldBe(name);
        title.Description.ShouldBe(description);
        title.ReleaseDate.ShouldBe(releaseDate);
        title.Type.ShouldBe(type);
        title.DomainEvents.OfType<TitleCreated>().Any(tc => tc.TitleId == title.Id).ShouldBeTrue();
    }

    [Fact]
    public void Constructor_Should_Throw_If_Name_Empty()
    {
        Should.Throw<ArgumentException>(() => new Title("", "desc", DateTime.Now, TitleType.Movie));
    }

    [Fact]
    public void Constructor_Should_Throw_If_Name_Null()
    {
        Should.Throw<ArgumentException>(() => new Title(null!, "desc", DateTime.Now, TitleType.Movie));
    }

    [Fact]
    public void UpdateDetails_Should_Update_Properties_And_Raise_Event()
    {
        var title = new Title("Original", "desc", DateTime.Now, TitleType.Movie);
        var newName = "Updated Title";
        var newDescription = "Updated description";
        var newReleaseDate = new DateTime(2024, 1, 1);

        title.UpdateDetails(newName, newDescription, newReleaseDate);

        title.Name.ShouldBe(newName);
        title.Description.ShouldBe(newDescription);
        title.ReleaseDate.ShouldBe(newReleaseDate);
        title.DomainEvents.OfType<TitleUpdated>().Any(tu => tu.TitleId == title.Id).ShouldBeTrue();
    }

    [Fact]
    public void UpdateDetails_Should_Throw_If_Name_Empty()
    {
        var title = new Title("Original", "desc", DateTime.Now, TitleType.Movie);
        Should.Throw<ArgumentException>(() => title.UpdateDetails("", "desc", DateTime.Now));
    }
}