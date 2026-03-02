using Application.Books.Commands;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Application.Tests.Commands;

public class DeleteBookCommandHandlerTests
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    [Fact]
    public async Task Handle_WhenBookExists_DeletesAndReturnsTrue()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());

        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(1).Returns(book);

        var handler = new DeleteBookCommandHandler(repository);
        var command = new DeleteBookCommand(1);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().BeTrue();
        await repository.Received(1).GetByIdAsync(1);
        await repository.Received(1).DeleteAsync(1);
    }

    [Fact]
    public async Task Handle_WhenBookNotFound_ReturnsFalse()
    {
        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(999).Returns((Book?)null);

        var handler = new DeleteBookCommandHandler(repository);
        var command = new DeleteBookCommand(999);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().BeFalse();
        await repository.Received(1).GetByIdAsync(999);
        await repository.DidNotReceive().DeleteAsync(Arg.Any<long>());
    }
}
