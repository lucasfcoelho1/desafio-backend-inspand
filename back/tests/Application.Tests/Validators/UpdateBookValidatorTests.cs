using Application.Books.Commands;
using Application.Books.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.Tests.Validators;

public class UpdateBookValidatorTests
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    private readonly UpdateBookValidator _validator = new();

    [Fact]
    public void Validate_WhenValid_ShouldNotHaveErrors()
    {
        var command = new UpdateBookCommand(1, ValidTitle(), ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenIdZero_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(0, ValidTitle(), ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("Id is required");
    }

    [Fact]
    public void Validate_WhenIdNegative_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(-1, ValidTitle(), ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("Id is required");
    }

    [Fact]
    public void Validate_WhenTitleEmpty_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(1, string.Empty, ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title is required");
    }

    [Fact]
    public void Validate_WhenTitleTooShort_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(1, new string('a', 9), ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title must be between 10 and 100 characters");
    }

    [Fact]
    public void Validate_WhenTitleTooLong_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(1, new string('a', 101), ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title must be between 10 and 100 characters");
    }

    [Fact]
    public void Validate_WhenAuthorEmpty_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(1, ValidTitle(), string.Empty, ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Author)
            .WithErrorMessage("Author is required");
    }

    [Fact]
    public void Validate_WhenAuthorTooShort_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(1, ValidTitle(), new string('b', 9), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Author)
            .WithErrorMessage("Author must be between 10 and 100 characters");
    }

    [Fact]
    public void Validate_WhenDescriptionEmpty_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(1, ValidTitle(), ValidAuthor(), string.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("Description is required");
    }

    [Fact]
    public void Validate_WhenDescriptionTooLong_ShouldHaveValidationError()
    {
        var command = new UpdateBookCommand(1, ValidTitle(), ValidAuthor(), new string('c', 1025));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("Description must not exceed 1024 characters");
    }
}
