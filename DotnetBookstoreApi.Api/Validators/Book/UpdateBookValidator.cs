using DotnetBookstoreApi.Api.Communication.Requests;
using FluentValidation;

namespace DotnetBookstoreApi.Api.Validators.Book;

public class UpdateBookValidator : AbstractValidator<RequestUpdateBookJson>
{
    public UpdateBookValidator()
    {
        RuleFor(book => book.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MinimumLength(2).WithMessage("Title must be at least 2 characters long.")
            .MaximumLength(120).WithMessage("Title cannot exceed 120 characters.");

        RuleFor(book => book.Author)
            .NotEmpty().WithMessage("Author is required.")
            .MinimumLength(2).WithMessage("Author must be at least 2 characters long.")
            .MaximumLength(120).WithMessage("Author cannot exceed 120 characters.");

        RuleFor(book => book.Genre)
            .IsInEnum().WithMessage("Genre must be a valid enum value.");

        RuleFor(book => book.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");

        RuleFor(book => book.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");
    }
}