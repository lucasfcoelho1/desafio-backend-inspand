using Application.Books;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Books.Commands;

public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, BookResponse>
{
    private readonly IBookRepository _bookRepository;

    public CreateBookCommandHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<BookResponse> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var existingBook = await _bookRepository.GetByTitleAsync(request.Title);
        if (existingBook is not null)
            throw new InvalidOperationException("A book with this title already exists.");

        var book = Book.Create(request.Title, request.Author, request.Description);
        await _bookRepository.InsertAsync(book);

        return new BookResponse(
            book.Id,
            book.Title,
            book.Author,
            book.Description,
            book.CreatedDate,
            book.LastUpdatedDate);
    }
}
