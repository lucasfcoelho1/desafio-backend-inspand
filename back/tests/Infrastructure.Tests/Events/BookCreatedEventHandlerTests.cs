using Domain.Entities;
using Domain.Events;
using Domain.Interfaces;
using FluentAssertions;
using Infrastructure.Events;
using NSubstitute;
using Xunit;

namespace Infrastructure.Tests.Events;

public class BookCreatedEventHandlerTests
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    [Fact]
    public async Task Handle_WhenEventReceived_CallsSendEmailWithCorrectParameters()
    {
        var emailService = Substitute.For<IEmailService>();
        var handler = new BookCreatedEventHandler(emailService);

        var book = new Book(ValidTitle(), ValidAuthor(), ValidDescription());
        var bookCreatedEvent = new BookCreatedEvent(book);
        var notification = new DomainEventNotification<BookCreatedEvent>(bookCreatedEvent);

        await handler.Handle(notification, CancellationToken.None);

        emailService.Received(1).SendEmail(
            "developers@inspand.com.br",
            Arg.Is<string>(m => m.Contains("TransactionId=") && m.Contains(book.Title) && m.Contains(book.Author)));
    }

    [Fact]
    public async Task Handle_WhenEventReceived_MessageContainsTitleAndAuthor()
    {
        var title = ValidTitle();
        var author = ValidAuthor();
        var book = new Book(title, author, ValidDescription());
        var bookCreatedEvent = new BookCreatedEvent(book);
        var notification = new DomainEventNotification<BookCreatedEvent>(bookCreatedEvent);

        string? capturedMessage = null;
        var emailService = Substitute.For<IEmailService>();
        emailService.When(x => x.SendEmail(Arg.Any<string>(), Arg.Any<string>()))
            .Do(call => capturedMessage = (string)call.Args()[1]);

        var handler = new BookCreatedEventHandler(emailService);
        await handler.Handle(notification, CancellationToken.None);

        capturedMessage.Should().NotBeNull();
        capturedMessage.Should().Contain($"Title=\"{title}\"");
        capturedMessage.Should().Contain($"Author=\"{author}\"");
        capturedMessage.Should().Contain("New book added:");
    }
}
