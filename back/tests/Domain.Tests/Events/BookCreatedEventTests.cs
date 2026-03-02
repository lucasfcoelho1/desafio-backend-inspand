using Domain.Entities;
using Domain.Events;
using FluentAssertions;
using System.Reflection;
using Xunit;

namespace Domain.Tests.Events;

public class BookCreatedEventTests
{
    [Fact]
    public void Constructor_SetsBookReference()
    {
        var book = new Book(
            Faker.Lorem.Sentence(),
            Faker.Name.FullName(),
            Faker.Lorem.Paragraph());

        var bookCreatedEvent = new BookCreatedEvent(book);

        bookCreatedEvent.Book.Should().BeSameAs(book);
    }

    [Fact]
    public void Title_ReturnsBookTitle()
    {
        var title = Faker.Lorem.Sentence();
        var book = new Book(title, Faker.Name.FullName(), Faker.Lorem.Paragraph());

        var bookCreatedEvent = new BookCreatedEvent(book);

        bookCreatedEvent.Title.Should().Be(title);
    }

    [Fact]
    public void Author_ReturnsBookAuthor()
    {
        var author = Faker.Name.FullName();
        var book = new Book(Faker.Lorem.Sentence(), author, Faker.Lorem.Paragraph());

        var bookCreatedEvent = new BookCreatedEvent(book);

        bookCreatedEvent.Author.Should().Be(author);
    }

    [Fact]
    public void BookId_WhenBookHasDefaultId_ReturnsZero()
    {
        var book = new Book(
            Faker.Lorem.Sentence(),
            Faker.Name.FullName(),
            Faker.Lorem.Paragraph());

        var bookCreatedEvent = new BookCreatedEvent(book);

        bookCreatedEvent.BookId.Should().Be(0);
    }

    [Fact]
    public void BookId_WhenBookHasIdSet_ReturnsBookId()
    {
        const long expectedId = 42;
        var book = new Book(
            Faker.Lorem.Sentence(),
            Faker.Name.FullName(),
            Faker.Lorem.Paragraph());

        SetBookId(book, expectedId);

        var bookCreatedEvent = new BookCreatedEvent(book);

        bookCreatedEvent.BookId.Should().Be(expectedId);
    }

    [Fact]
    public void InheritsFromDomainEvent()
    {
        var book = new Book(
            Faker.Lorem.Sentence(),
            Faker.Name.FullName(),
            Faker.Lorem.Paragraph());
        var bookCreatedEvent = new BookCreatedEvent(book);

        bookCreatedEvent.Should().BeAssignableTo<DomainEvent>();
        bookCreatedEvent.DateOccurred.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        bookCreatedEvent.IsPublished.Should().BeFalse();
    }

    private static void SetBookId(Book book, long id)
    {
        var idProperty = typeof(Book).GetProperty(
            nameof(Entity<Book>.Id),
            BindingFlags.Public | BindingFlags.Instance);

        idProperty.Should().NotBeNull();
        idProperty!.SetValue(book, id);
    }
}
