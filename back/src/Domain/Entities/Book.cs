using Domain.Events;
using FluentValidation;
using FluentValidation.Results;

namespace Domain.Entities;

public class Book : Entity<Book>
{
    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    private Book()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .Length(10, 100)
            .WithMessage("Title must be between 10 and 100 characters");

        RuleFor(x => x.Author)
            .NotEmpty()
            .WithMessage("Author is required")
            .Length(10, 100)
            .WithMessage("Author must be between 10 and 100 characters");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required")
            .MaximumLength(1024)
            .WithMessage("Description must not exceed 1024 characters");
    }

    public Book(string title, string author, string description) : this()
    {
        Title = title;
        Author = author;
        Description = description;
    }

    public static Book Create(string title, string author, string description)
    {
        var book = new Book(title, author, description);
        if (!book.IsValid())
            throw new ValidationException(book.ValidationResult.Errors);

        book.DomainEvents.Add(new BookCreatedEvent(book));
        return book;
    }

    public void Update(string title, string author, string description)
    {
        Title = title;
        Author = author;
        Description = description;
    }

    public override bool IsValid()
    {
        ValidationResult = Validate(this);
        return ValidationResult.IsValid;
    }
}
