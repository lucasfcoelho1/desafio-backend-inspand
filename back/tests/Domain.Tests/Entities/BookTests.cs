using Domain.Entities;
using Domain.Events;
using FluentAssertions;
using FluentValidation;
using Xunit;

namespace Domain.Tests.Entities;

public class BookTests
{
    private const int MinTitleLength = 10;
    private const int MaxTitleLength = 100;
    private const int MinAuthorLength = 10;
    private const int MaxAuthorLength = 100;
    private const int MaxDescriptionLength = 1024;
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    [Fact]
    public void Constructor_WithValidData_CreatesBookWithCorrectProperties()
    {
        var title = ValidTitle();
        var author = ValidAuthor();
        var description = ValidDescription();

        var book = new Book(title, author, description);

        book.Title.Should().Be(title);
        book.Author.Should().Be(author);
        book.Description.Should().Be(description);
    }

    [Fact]
    public void IsValid_WhenAllFieldsAreValid_ReturnsTrue()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());

        var result = book.IsValid();

        result.Should().BeTrue();
        book.ValidationResult.IsValid.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WhenTitleIsEmpty_ReturnsFalse()
    {
        var book = new Book(string.Empty, ValidAuthor(), ValidDescription());

        var result = book.IsValid();

        result.Should().BeFalse();
        book.ValidationResult.Errors.Should().Contain(e =>
            e.PropertyName == nameof(Book.Title) &&
            e.ErrorMessage == "Title is required");
    }

    [Fact]
    public void IsValid_WhenTitleIsTooShort_ReturnsFalse()
    {
        var title = Faker.Lorem.Sentence()[..(MinTitleLength - 1)];
        var book = new Book(title, ValidAuthor(), ValidDescription());

        var result = book.IsValid();

        result.Should().BeFalse();
        book.ValidationResult.Errors.Should().Contain(e =>
            e.PropertyName == nameof(Book.Title) &&
            e.ErrorMessage == "Title must be between 10 and 100 characters");
    }

    [Fact]
    public void IsValid_WhenTitleIsTooLong_ReturnsFalse()
    {
        var title = Faker.Lorem.Paragraph(10)[..(MaxTitleLength + 1)];
        var book = new Book(title, ValidAuthor(), ValidDescription());

        var result = book.IsValid();

        result.Should().BeFalse();
        book.ValidationResult.Errors.Should().Contain(e =>
            e.PropertyName == nameof(Book.Title) &&
            e.ErrorMessage == "Title must be between 10 and 100 characters");
    }

    [Fact]
    public void IsValid_WhenAuthorIsEmpty_ReturnsFalse()
    {
        var book = new Book(ValidTitle(), string.Empty, ValidDescription());

        var result = book.IsValid();

        result.Should().BeFalse();
        book.ValidationResult.Errors.Should().Contain(e =>
            e.PropertyName == nameof(Book.Author) &&
            e.ErrorMessage == "Author is required");
    }

    [Fact]
    public void IsValid_WhenAuthorIsTooShort_ReturnsFalse()
    {
        var author = Faker.Lorem.Sentence()[..(MinAuthorLength - 1)];
        var book = new Book(ValidTitle(), author, ValidDescription());

        var result = book.IsValid();

        result.Should().BeFalse();
        book.ValidationResult.Errors.Should().Contain(e =>
            e.PropertyName == nameof(Book.Author) &&
            e.ErrorMessage == "Author must be between 10 and 100 characters");
    }

    [Fact]
    public void IsValid_WhenAuthorIsTooLong_ReturnsFalse()
    {
        var author = Faker.Lorem.Paragraph(10)[..(MaxAuthorLength + 1)];
        var book = new Book(ValidTitle(), author, ValidDescription());

        var result = book.IsValid();

        result.Should().BeFalse();
        book.ValidationResult.Errors.Should().Contain(e =>
            e.PropertyName == nameof(Book.Author) &&
            e.ErrorMessage == "Author must be between 10 and 100 characters");
    }

    [Fact]
    public void IsValid_WhenDescriptionIsEmpty_ReturnsFalse()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), string.Empty);

        var result = book.IsValid();

        result.Should().BeFalse();
        book.ValidationResult.Errors.Should().Contain(e =>
            e.PropertyName == nameof(Book.Description) &&
            e.ErrorMessage == "Description is required");
    }

    [Fact]
    public void IsValid_WhenDescriptionExceeds1024Characters_ReturnsFalse()
    {
        var description = string.Concat(Enumerable.Repeat(Faker.Lorem.Paragraph(), 20))[..(MaxDescriptionLength + 1)];
        var book = new Book(ValidTitle(), ValidAuthor(), description);

        var result = book.IsValid();

        result.Should().BeFalse();
        book.ValidationResult.Errors.Should().Contain(e =>
            e.PropertyName == nameof(Book.Description) &&
            e.ErrorMessage == "Description must not exceed 1024 characters");
    }

    [Fact]
    public void Create_WithValidData_ReturnsBookWithBookCreatedEventInDomainEvents()
    {
        var title = ValidTitle();
        var author = ValidAuthor();
        var description = ValidDescription();

        var book = Book.Create(title, author, description);

        book.Should().NotBeNull();
        book.Title.Should().Be(title);
        book.Author.Should().Be(author);
        book.Description.Should().Be(description);
        book.DomainEvents.Should().HaveCount(1);
        book.DomainEvents[0].Should().BeOfType<BookCreatedEvent>();
        var bookCreatedEvent = (BookCreatedEvent)book.DomainEvents[0];
        bookCreatedEvent.Book.Should().BeSameAs(book);
        bookCreatedEvent.Title.Should().Be(title);
        bookCreatedEvent.Author.Should().Be(author);
    }

    [Fact]
    public void Create_WithInvalidData_ThrowsValidationException()
    {
        var invalidTitle = Faker.Lorem.Sentence()[..(MinTitleLength - 1)];

        var act = () => Book.Create(invalidTitle, ValidAuthor(), ValidDescription());

        act.Should().Throw<ValidationException>()
            .Where(e => e.Errors.Any(f => f.PropertyName == nameof(Book.Title)));
    }

    [Fact]
    public void Create_WithMultipleValidationErrors_ThrowsValidationExceptionWithAllErrors()
    {
        var act = () => Book.Create(
            Faker.Lorem.Sentence()[..(MinTitleLength - 1)],
            Faker.Lorem.Sentence()[..(MinAuthorLength - 1)],
            string.Empty);

        var exception = act.Should().Throw<ValidationException>().Which;
        exception.Errors.Should().HaveCountGreaterThan(1);
    }
}
