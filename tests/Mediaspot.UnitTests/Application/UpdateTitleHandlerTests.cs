using Mediaspot.Application.Common;
using Mediaspot.Application.Titles.Commands.Update;
using Mediaspot.Domain.Titles;
using Moq;
using Shouldly;

namespace Mediaspot.UnitTests;

public class UpdateTitleHandlerTests
{
    [Fact]
    public async Task Handle_Should_Update_Title_And_Save()
    {
        var mockRepo = new Mock<ITitleRepository>();
        var mockUow = new Mock<IUnitOfWork>();
        var handler = new UpdateTitleHandler(mockRepo.Object, mockUow.Object);
        var title = new Title("Original", "desc", DateTime.Now, TitleType.Movie);
        var command = new UpdateTitleCommand(title.Id, "Updated", "new desc", new DateTime(2024, 1, 1));

        mockRepo.Setup(r => r.GetByIdAsync(title.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync(title);
        mockRepo.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
               .ReturnsAsync((Title?)null);

        await handler.Handle(command, CancellationToken.None);

        title.Name.ShouldBe("Updated");
        title.Description.ShouldBe("new desc");
        mockRepo.Verify(r => r.UpdateAsync(title, It.IsAny<CancellationToken>()), Times.Once);
        mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_If_Title_Not_Found()
    {
        var mockRepo = new Mock<ITitleRepository>();
        var mockUow = new Mock<IUnitOfWork>();
        var handler = new UpdateTitleHandler(mockRepo.Object, mockUow.Object);
        var command = new UpdateTitleCommand(Guid.NewGuid(), "Updated", "desc", DateTime.Now);

        mockRepo.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync((Title?)null);

        await Should.ThrowAsync<InvalidOperationException>(() => 
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_Should_Throw_If_Name_Already_Exists()
    {
        var mockRepo = new Mock<ITitleRepository>();
        var mockUow = new Mock<IUnitOfWork>();
        var handler = new UpdateTitleHandler(mockRepo.Object, mockUow.Object);
        var title = new Title("Original", "desc", DateTime.Now, TitleType.Movie);
        var existingTitle = new Title("Updated", "desc", DateTime.Now, TitleType.Movie);
        var command = new UpdateTitleCommand(title.Id, "Updated", "new desc", DateTime.Now);

        mockRepo.Setup(r => r.GetByIdAsync(title.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync(title);
        mockRepo.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
               .ReturnsAsync(existingTitle);

        await Should.ThrowAsync<InvalidOperationException>(() => 
            handler.Handle(command, CancellationToken.None));
    }
}