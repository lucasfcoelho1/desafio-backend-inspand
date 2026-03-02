using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

namespace Infrastructure.Tests.Data.Repositories;

public class BookRepositoryTests : IDisposable
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    private readonly SqlDbContext _context;
    private readonly BookRepository _repository;

    public BookRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<SqlDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var domainEventHandler = Substitute.For<IDomainEventHandler>();
        _context = new SqlDbContext(options, domainEventHandler);
        _context.Database.EnsureCreated();

        _repository = new BookRepository(_context);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task GetPagedAsync_WhenBooksExist_ReturnsPagedResult()
    {
        var book1 = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        var book2 = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        book1.SetLastAction();
        book2.SetLastAction();

        _context.Books.AddRange(book1, book2);
        await _context.SaveChangesAsync();

        var result = await _repository.GetPagedAsync(1, 10);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetPagedAsync_WhenPage2_ReturnsSecondPage()
    {
        for (int i = 0; i < 15; i++)
        {
            var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
            book.SetLastAction();
            _context.Books.Add(book);
        }
        await _context.SaveChangesAsync();

        var result = await _repository.GetPagedAsync(2, 10);

        result.Items.Should().HaveCount(5);
        result.Page.Should().Be(2);
        result.TotalCount.Should().Be(15);
    }

    [Fact]
    public async Task GetPagedAsync_WhenNoBooks_ReturnsEmpty()
    {
        var result = await _repository.GetPagedAsync(1, 10);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task GetByTitleAsync_WhenBookExists_ReturnsBook()
    {
        var title = ValidTitle();
        var book = new Book(title, ValidAuthor(), ValidDescription());
        book.SetLastAction();
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByTitleAsync(title);

        result.Should().NotBeNull();
        result!.Title.Should().Be(title);
    }

    [Fact]
    public async Task GetByTitleAsync_WhenBookNotExists_ReturnsNull()
    {
        var result = await _repository.GetByTitleAsync("NonExistentTitle12345");

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByTitleExceptAsync_WhenOtherBookHasTitle_ReturnsThatBook()
    {
        var title = ValidTitle();
        var book1 = new Book(title, ValidAuthor(), ValidDescription());
        var book2 = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        book1.SetLastAction();
        book2.SetLastAction();
        _context.Books.AddRange(book1, book2);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByTitleExceptAsync(title, book2.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(book1.Id);
    }

    [Fact]
    public async Task GetByTitleExceptAsync_WhenExcludedIdMatches_ReturnsNull()
    {
        var title = ValidTitle();
        var book = new Book(title, ValidAuthor(), ValidDescription());
        book.SetLastAction();
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByTitleExceptAsync(title, book.Id);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByTitleExceptAsync_WhenNoBookWithTitle_ReturnsNull()
    {
        var result = await _repository.GetByTitleExceptAsync("NonExistentTitle12345", 1);

        result.Should().BeNull();
    }
}
