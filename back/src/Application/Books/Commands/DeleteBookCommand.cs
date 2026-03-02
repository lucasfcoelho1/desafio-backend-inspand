using MediatR;

namespace Application.Books.Commands;

public record DeleteBookCommand(long Id) : IRequest<bool>;
