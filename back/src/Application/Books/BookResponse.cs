namespace Application.Books;

public record BookResponse(
    long Id,
    string Title,
    string Author,
    string Description,
    DateTime CreatedDate,
    DateTime? LastUpdatedDate);
