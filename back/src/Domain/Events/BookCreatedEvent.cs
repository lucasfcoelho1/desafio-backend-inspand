using Domain.Entities;

namespace Domain.Events;

public class BookCreatedEvent : DomainEvent
{
    public long BookId => Book.Id;
    public string Title => Book.Title;
    public string Author => Book.Author;
    public Book Book { get; }

    public BookCreatedEvent(Book book)
    {
        Book = book;
    }
}
