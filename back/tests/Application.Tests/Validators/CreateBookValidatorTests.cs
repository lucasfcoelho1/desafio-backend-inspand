using Application.Books.Commands;
using Application.Books.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace Application.Tests.Validators;

public class CreateBookValidatorTests
{
    private const int ValidLength = 50;

    private static string ValidTitle() => Faker.Lorem.Sentence();
    private static string ValidAuthor() => Faker.Name.FullName();
    private static string ValidDescription() => Faker.Lorem.Paragraph()[..ValidLength];

    private readonly CreateBookValidator _validator = new();

    [Fact]
    public void Validate_WhenValid_ShouldNotHaveErrors()
    {
        var command = new CreateBookCommand(ValidTitle(), ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenTitleEmpty_ShouldHaveValidationError()
    {
        var command = new CreateBookCommand(string.Empty, ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title is required");
    }

    [Fact]
    public void Validate_WhenTitleTooShort_ShouldHaveValidationError()
    {
        var command = new CreateBookCommand(new string('a', 9), ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title must be between 10 and 100 characters");
    }

    [Fact]
    public void Validate_WhenTitleTooLong_ShouldHaveValidationError()
    {
        var command = new CreateBookCommand(new string('a', 101), ValidAuthor(), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title must be between 10 and 100 characters");
    }

    [Fact]
    public void Validate_WhenAuthorEmpty_ShouldHaveValidationError()
    {
        var command = new CreateBookCommand(ValidTitle(), string.Empty, ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Author)
            .WithErrorMessage("Author is required");
    }

    [Fact]
    public void Validate_WhenAuthorTooShort_ShouldHaveValidationError()
    {
        var command = new CreateBookCommand(ValidTitle(), new string('b', 9), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Author)
            .WithErrorMessage("Author must be between 10 and 100 characters");
    }

    [Fact]
    public void Validate_WhenAuthorTooLong_ShouldHaveValidationError()
    {
        var command = new CreateBookCommand(ValidTitle(), new string('b', 101), ValidDescription());

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Author)
            .WithErrorMessage("Author must be between 10 and 100 characters");
    }

    [Fact]
    public void Validate_WhenDescriptionEmpty_ShouldHaveValidationError()
    {
        var command = new CreateBookCommand(ValidTitle(), ValidAuthor(), string.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("Description is required");
    }

    [Fact]
    public void Validate_WhenDescriptionTooLong_ShouldHaveValidationError()
    {
        var command = new CreateBookCommand(ValidTitle(), ValidAuthor(), new string('c', 1025));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("Description must not exceed 1024 characters");
    }

    [Fact]
    public void Validate_WhenMultipleErrors_ShouldHaveAllErrors()
    {
        var command = new CreateBookCommand(new string('a', 5), new string('b', 5), string.Empty);

        var result = _validator.TestValidate(command);

        result.Errors.Should().HaveCountGreaterThanOrEqualTo(3);
    }
}
