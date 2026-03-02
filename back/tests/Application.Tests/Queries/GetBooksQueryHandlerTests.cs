using Application.Books;
using Application.Books.Queries;
using Domain.Common;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Application.Tests.Queries;

public class GetBooksQueryHandlerTests
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    [Fact]
    public async Task Handle_ReturnsPagedResultWithMappedItems()
    {
        var books = new List<Book>
        {
            new(ValidTitle(), ValidAuthor(), ValidDescription()),
            new(ValidTitle(), ValidAuthor(), ValidDescription())
        };
        books[0].SetLastAction();
        books[1].SetLastAction();

        var pagedResult = new Domain.Common.PagedResult<Book>(books, 1, 10, 2);

        var repository = Substitute.For<IBookRepository>();
        repository.GetPagedAsync(1, 10).Returns(pagedResult);

        var handler = new GetBooksQueryHandler(repository);
        var query = new GetBooksQuery(1, 10);

        var result = await handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(2);
        result.TotalPages.Should().Be(1);

        result.Items[0].Title.Should().Be(books[0].Title);
        result.Items[0].Author.Should().Be(books[0].Author);
        result.Items[1].Title.Should().Be(books[1].Title);
        result.Items[1].Author.Should().Be(books[1].Author);

        await repository.Received(1).GetPagedAsync(1, 10);
    }

    [Fact]
    public async Task Handle_WhenNoBooks_ReturnsEmptyPagedResult()
    {
        var emptyPagedResult = new Domain.Common.PagedResult<Book>([], 1, 10, 0);

        var repository = Substitute.For<IBookRepository>();
        repository.GetPagedAsync(1, 10).Returns(emptyPagedResult);

        var handler = new GetBooksQueryHandler(repository);
        var query = new GetBooksQuery(1, 10);

        var result = await handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }
}
