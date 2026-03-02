using Application.Books;
using MediatR;

namespace Application.Books.Queries;

public record GetBookByIdQuery(long Id) : IRequest<BookResponse?>;
