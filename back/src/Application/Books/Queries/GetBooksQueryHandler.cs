using Application.Books;
using Application.Common;
using Domain.Interfaces;
using MediatR;

namespace Application.Books.Queries;

public class GetBooksQueryHandler : IRequestHandler<GetBooksQuery, PagedResult<BookResponse>>
{
    private readonly IBookRepository _bookRepository;

    public GetBooksQueryHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<PagedResult<BookResponse>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _bookRepository.GetPagedAsync(request.Page, request.PageSize);
        var items = pagedResult.Items
            .Select(b => new BookResponse(
                b.Id,
                b.Title,
                b.Author,
                b.Description,
                b.CreatedDate,
                b.LastUpdatedDate))
            .ToList();

        return new PagedResult<BookResponse>(items, pagedResult.Page, pagedResult.PageSize, pagedResult.TotalCount);
    }
}
