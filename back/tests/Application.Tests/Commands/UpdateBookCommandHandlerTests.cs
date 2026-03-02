using System.Reflection;
using Application.Books;
using Application.Books.Commands;
using Application.Common.Exceptions;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using FluentValidation;
using NSubstitute;
using Xunit;

namespace Application.Tests.Commands;

public class UpdateBookCommandHandlerTests
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    [Fact]
    public async Task Handle_WhenValid_UpdatesBookAndReturnsResponse()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        SetBookId(book, 1);

        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(1).Returns(book);
        repository.GetByTitleExceptAsync(Arg.Any<string>(), 1).Returns((Book?)null);

        var handler = new UpdateBookCommandHandler(repository);
        var newTitle = ValidTitle();
        var newAuthor = ValidAuthor();
        var newDescription = ValidDescription();
        var command = new UpdateBookCommand(1, newTitle, newAuthor, newDescription);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Title.Should().Be(newTitle);
        result.Author.Should().Be(newAuthor);
        result.Description.Should().Be(newDescription);
        await repository.Received(1).GetByIdAsync(1);
        await repository.Received(1).GetByTitleExceptAsync(newTitle, 1);
        await repository.Received(1).UpdateAsync(Arg.Is<Book>(b =>
            b.Id == 1 &&
            b.Title == newTitle &&
            b.Author == newAuthor &&
            b.Description == newDescription));
    }

    [Fact]
    public async Task Handle_WhenBookNotFound_ReturnsNull()
    {
        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(Arg.Any<long>()).Returns((Book?)null);

        var handler = new UpdateBookCommandHandler(repository);
        var command = new UpdateBookCommand(999, ValidTitle(), ValidAuthor(), ValidDescription());

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().BeNull();
        await repository.Received(1).GetByIdAsync(999);
        await repository.DidNotReceive().GetByTitleExceptAsync(Arg.Any<string>(), Arg.Any<long>());
        await repository.DidNotReceive().UpdateAsync(Arg.Any<Book>());
    }

    [Fact]
    public async Task Handle_WhenDuplicateTitle_ThrowsDuplicateBookTitleException()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        SetBookId(book, 1);

        var existingBookWithSameTitle = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        SetBookId(existingBookWithSameTitle, 2);

        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(1).Returns(book);
        repository.GetByTitleExceptAsync(Arg.Any<string>(), 1).Returns(existingBookWithSameTitle);

        var handler = new UpdateBookCommandHandler(repository);
        var duplicateTitle = existingBookWithSameTitle.Title;
        var command = new UpdateBookCommand(1, duplicateTitle, ValidAuthor(), ValidDescription());

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DuplicateBookTitleException>()
            .WithMessage("A book with this title already exists.");
        await repository.DidNotReceive().UpdateAsync(Arg.Any<Book>());
    }

    [Fact]
    public async Task Handle_WhenInvalidTitle_ThrowsValidationException()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        SetBookId(book, 1);

        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(1).Returns(book);
        repository.GetByTitleExceptAsync(Arg.Any<string>(), 1).Returns((Book?)null);

        var handler = new UpdateBookCommandHandler(repository);
        var command = new UpdateBookCommand(1, new string('X', 9), ValidAuthor(), ValidDescription());

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(e => e.Errors.Any(f => f.PropertyName == nameof(Book.Title)));
        await repository.DidNotReceive().UpdateAsync(Arg.Any<Book>());
    }

    [Fact]
    public async Task Handle_WhenInvalidAuthor_ThrowsValidationException()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        SetBookId(book, 1);

        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(1).Returns(book);
        repository.GetByTitleExceptAsync(Arg.Any<string>(), 1).Returns((Book?)null);

        var handler = new UpdateBookCommandHandler(repository);
        var command = new UpdateBookCommand(1, ValidTitle(), new string('Y', 9), ValidDescription());

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(e => e.Errors.Any(f => f.PropertyName == nameof(Book.Author)));
        await repository.DidNotReceive().UpdateAsync(Arg.Any<Book>());
    }

    [Fact]
    public async Task Handle_WhenInvalidDescription_ThrowsValidationException()
    {
        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        SetBookId(book, 1);

        var repository = Substitute.For<IBookRepository>();
        repository.GetByIdAsync(1).Returns(book);
        repository.GetByTitleExceptAsync(Arg.Any<string>(), 1).Returns((Book?)null);

        var handler = new UpdateBookCommandHandler(repository);
        var command = new UpdateBookCommand(1, ValidTitle(), ValidAuthor(), string.Empty);

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(e => e.Errors.Any(f => f.PropertyName == nameof(Book.Description)));
        await repository.DidNotReceive().UpdateAsync(Arg.Any<Book>());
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
