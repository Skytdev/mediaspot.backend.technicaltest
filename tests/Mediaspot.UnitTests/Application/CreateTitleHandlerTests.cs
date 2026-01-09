using Mediaspot.Application.Common;
using Mediaspot.Application.Titles.Commands.Create;
using Mediaspot.Domain.Titles;
using Moq;
using Shouldly;

namespace Mediaspot.UnitTests;

public class CreateTitleHandlerTests
{
    [Fact]
    public async Task Handle_Should_Create_Title_And_Return_Id()
    {
        var mockRepo = new Mock<ITitleRepository>();
        var mockUow = new Mock<IUnitOfWork>();
        var handler = new CreateTitleHandler(mockRepo.Object, mockUow.Object);
        var command = new CreateTitleCommand("The Matrix", "Sci-fi movie", new DateTime(1999, 3, 31), TitleType.Movie);

        mockRepo.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
               .ReturnsAsync((Title?)null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.ShouldNotBe(Guid.Empty);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Title>(), It.IsAny<CancellationToken>()), Times.Once);
        mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_If_Title_Already_Exists()
    {
        var mockRepo = new Mock<ITitleRepository>();
        var mockUow = new Mock<IUnitOfWork>();
        var handler = new CreateTitleHandler(mockRepo.Object, mockUow.Object);
        var command = new CreateTitleCommand("The Matrix", "Sci-fi movie", new DateTime(1999, 3, 31), TitleType.Movie);
        var existingTitle = new Title("The Matrix", "desc", DateTime.Now, TitleType.Movie);

        mockRepo.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
               .ReturnsAsync(existingTitle);

        await Should.ThrowAsync<InvalidOperationException>(() => 
            handler.Handle(command, CancellationToken.None));
    }
}