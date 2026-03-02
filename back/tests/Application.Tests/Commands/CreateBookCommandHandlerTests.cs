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

public class CreateBookCommandHandlerTests
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    [Fact]
    public async Task Handle_WhenValid_CreatesBookAndReturnsResponse()
    {
        var repository = Substitute.For<IBookRepository>();
        repository.GetByTitleAsync(Arg.Any<string>()).Returns((Book?)null);
        repository.When(x => x.InsertAsync(Arg.Any<Book>())).Do(callInfo =>
        {
            var book = callInfo.Arg<Book>();
            book.SetLastAction();
        });

        var handler = new CreateBookCommandHandler(repository);
        var command = new CreateBookCommand(ValidTitle(), ValidAuthor(), ValidDescription());

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Title.Should().Be(command.Title);
        result.Author.Should().Be(command.Author);
        result.Description.Should().Be(command.Description);
        result.CreatedDate.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(5));
        await repository.Received(1).GetByTitleAsync(command.Title);
        await repository.Received(1).InsertAsync(Arg.Is<Book>(b =>
            b.Title == command.Title &&
            b.Author == command.Author &&
            b.Description == command.Description));
    }

    [Fact]
    public async Task Handle_WhenDuplicateTitle_ThrowsDuplicateBookTitleException()
    {
        var existingBook = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        var repository = Substitute.For<IBookRepository>();
        repository.GetByTitleAsync(Arg.Any<string>()).Returns(existingBook);

        var handler = new CreateBookCommandHandler(repository);
        var command = new CreateBookCommand(ValidTitle(), ValidAuthor(), ValidDescription());

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DuplicateBookTitleException>()
            .WithMessage("A book with this title already exists.");
        await repository.DidNotReceive().InsertAsync(Arg.Any<Book>());
    }

    [Fact]
    public async Task Handle_WhenInvalidTitle_ThrowsValidationException()
    {
        var repository = Substitute.For<IBookRepository>();
        repository.GetByTitleAsync(Arg.Any<string>()).Returns((Book?)null);

        var handler = new CreateBookCommandHandler(repository);
        var command = new CreateBookCommand(
            new string('X', 9),
            ValidAuthor(),
            ValidDescription());

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(e => e.Errors.Any(f => f.PropertyName == nameof(Book.Title)));
        await repository.DidNotReceive().InsertAsync(Arg.Any<Book>());
    }

    [Fact]
    public async Task Handle_WhenInvalidAuthor_ThrowsValidationException()
    {
        var repository = Substitute.For<IBookRepository>();
        repository.GetByTitleAsync(Arg.Any<string>()).Returns((Book?)null);

        var handler = new CreateBookCommandHandler(repository);
        var command = new CreateBookCommand(
            ValidTitle(),
            new string('Y', 9),
            ValidDescription());

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(e => e.Errors.Any(f => f.PropertyName == nameof(Book.Author)));
        await repository.DidNotReceive().InsertAsync(Arg.Any<Book>());
    }

    [Fact]
    public async Task Handle_WhenInvalidDescription_ThrowsValidationException()
    {
        var repository = Substitute.For<IBookRepository>();
        repository.GetByTitleAsync(Arg.Any<string>()).Returns((Book?)null);

        var handler = new CreateBookCommandHandler(repository);
        var command = new CreateBookCommand(
            ValidTitle(),
            ValidAuthor(),
            string.Empty);

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .Where(e => e.Errors.Any(f => f.PropertyName == nameof(Book.Description)));
        await repository.DidNotReceive().InsertAsync(Arg.Any<Book>());
    }
}
