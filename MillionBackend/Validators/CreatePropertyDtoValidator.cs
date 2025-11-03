using FluentValidation;
using MillionBackend.Dtos;

namespace MillionBackend.Validators;

public class CreatePropertyDtoValidator : AbstractValidator<CreatePropertyDto>
{
    public CreatePropertyDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Property name is required")
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters")
            .Must(name => !name.Contains("http", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Name cannot contain URLs");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0")
            .LessThan(10000000000).WithMessage("Price must be less than 10 billion");

        RuleFor(x => x.CodeInternal)
            .NotEmpty().WithMessage("Internal code is required")
            .MaximumLength(50).WithMessage("Code cannot exceed 50 characters")
            .Matches(@"^[A-Z0-9\-]+$").WithMessage("Code must contain only uppercase letters, numbers, and hyphens");

        RuleFor(x => x.Year)
            .InclusiveBetween(1800, DateTime.Now.Year + 5)
            .WithMessage($"Year must be between 1800 and {DateTime.Now.Year + 5}");

        RuleFor(x => x.Owner)
            .NotNull().WithMessage("Owner information is required")
            .SetValidator(new CreateOwnerDtoValidator());
    }
}

public class CreateOwnerDtoValidator : AbstractValidator<CreateOwnerDto>
{
    public CreateOwnerDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Owner name is required")
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Owner address is required")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters");

        RuleFor(x => x.Birthday)
            .LessThan(DateTime.Now).WithMessage("Birthday must be in the past")
            .When(x => x.Birthday.HasValue);
    }
}


