using Application.Common;
using Application.Books;
using MediatR;

namespace Application.Books.Queries;

public record GetBooksQuery(int Page, int PageSize) : IRequest<PagedResult<BookResponse>>;
