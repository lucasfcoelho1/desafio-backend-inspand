using Application.Books;
using Domain.Interfaces;
using MediatR;

namespace Application.Books.Queries;

public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, BookResponse?>
{
    private readonly IBookRepository _bookRepository;

    public GetBookByIdQueryHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<BookResponse?> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(request.Id);
        if (book is null)
            return null;

        return new BookResponse(
            book.Id,
            book.Title,
            book.Author,
            book.Description,
            book.CreatedDate,
            book.LastUpdatedDate);
    }
}
