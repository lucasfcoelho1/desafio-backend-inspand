using Application.Books;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Books.Commands;

public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, BookResponse?>
{
    private readonly IBookRepository _bookRepository;

    public UpdateBookCommandHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<BookResponse?> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(request.Id);
        if (book is null)
            return null;

        var existingWithSameTitle = await _bookRepository.GetByTitleExceptAsync(request.Title, request.Id);
        if (existingWithSameTitle is not null)
            throw new InvalidOperationException("A book with this title already exists.");

        book.Update(request.Title, request.Author, request.Description);
        if (!book.IsValid())
            throw new FluentValidation.ValidationException(book.ValidationResult.Errors);

        await _bookRepository.UpdateAsync(book);

        return new BookResponse(
            book.Id,
            book.Title,
            book.Author,
            book.Description,
            book.CreatedDate,
            book.LastUpdatedDate);
    }
}
