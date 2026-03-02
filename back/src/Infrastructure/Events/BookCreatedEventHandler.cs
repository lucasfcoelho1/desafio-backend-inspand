using Domain.Events;
using Domain.Interfaces;
using MediatR;

namespace Infrastructure.Events;

public class BookCreatedEventHandler : INotificationHandler<DomainEventNotification<BookCreatedEvent>>
{
    private readonly IEmailService _emailService;

    public BookCreatedEventHandler(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public Task Handle(DomainEventNotification<BookCreatedEvent> notification, CancellationToken cancellationToken)
    {
        var bookCreatedEvent = notification.DomainEvent;
        var transactionId = Guid.NewGuid().ToString(); //Emulates a transaction ID
        var message = $"New book added: TransactionId=\"{transactionId}\", Title=\"{bookCreatedEvent.Title}\", Author=\"{bookCreatedEvent.Author}\"";
        _emailService.SendEmail("developers@inspand.com.br", message);
        return Task.CompletedTask;
    }
}
