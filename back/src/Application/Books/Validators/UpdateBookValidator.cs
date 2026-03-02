using Application.Books.Commands;
using FluentValidation;

namespace Application.Books.Validators;

public class UpdateBookValidator : AbstractValidator<UpdateBookCommand>
{
    public UpdateBookValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id is required");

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
}
