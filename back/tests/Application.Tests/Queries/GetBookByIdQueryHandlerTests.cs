using Application.Books;
using Application.Books.Queries;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Application.Tests.Queries;

public class GetBookByIdQueryHandlerTests
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    [Fact]
    public async Task Handle_WhenBookExists_ReturnsBookResponse()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        book.SetLastAction();

        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(1).Returns(book);

        var handler = new GetBookByIdQueryHandler(repository);
        var query = new GetBookByIdQuery(1);

        var result = await handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(book.Id);
        result.Title.Should().Be(book.Title);
        result.Author.Should().Be(book.Author);
        result.Description.Should().Be(book.Description);
        await repository.Received(1).GetByIdAsync(1);
    }

    [Fact]
    public async Task Handle_WhenBookNotFound_ReturnsNull()
    {
        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(999).Returns((Book?)null);

        var handler = new GetBookByIdQueryHandler(repository);
        var query = new GetBookByIdQuery(999);

        var result = await handler.Handle(query, CancellationToken.None);

        result.Should().BeNull();
        await repository.Received(1).GetByIdAsync(999);
    }
}
