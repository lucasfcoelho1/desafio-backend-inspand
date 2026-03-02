using Application.Books;
using MediatR;

namespace Application.Books.Commands;

public record UpdateBookCommand(long Id, string Title, string Author, string Description) : IRequest<BookResponse?>;
