using FluentValidation;
using Lingo.Application.Contracts;

namespace Lingo.Application.Validators;

public sealed class AuthRequestValidator : AbstractValidator<AuthRequest>
{
    public AuthRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .Matches("^[A-Za-z0-9_.-]{3,32}$")
            .WithMessage("Username must be 3–32 characters: letters, numbers, . _ -");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(200)
            .WithMessage("Password must be at least 8 characters.");
    }
}

public sealed class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(200)
            .WithMessage("New password must be at least 8 characters.")
            .NotEqual(x => x.CurrentPassword)
            .WithMessage("New password must be different from your current password.");
    }
}

public sealed class ProfileDtoValidator : AbstractValidator<ProfileDto>
{
    public ProfileDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Gender).NotEmpty();
        RuleFor(x => x.CountryCode).NotEmpty();
        RuleFor(x => x.City).MaximumLength(40).When(x => !string.IsNullOrWhiteSpace(x.City));
        RuleFor(x => x.OccupationCode).NotEmpty();
        RuleFor(x => x.HobbyCodes).NotNull().Must(h => h.Count is >= 2 and <= 3)
            .WithMessage("Pick 2 or 3 hobbies.");
        RuleFor(x => x.DailyGoal).InclusiveBetween(1, 3);
    }
}

public sealed class CompleteLessonRequestValidator : AbstractValidator<CompleteLessonRequest>
{
    public CompleteLessonRequestValidator()
    {
        RuleFor(x => x.Score).InclusiveBetween(0.0, 1.0);
    }
}

public sealed class CompleteReviewRequestValidator : AbstractValidator<CompleteReviewRequest>
{
    public CompleteReviewRequestValidator()
    {
        RuleFor(x => x.Answers).NotNull();
    }
}

public sealed class SaveSessionRequestValidator : AbstractValidator<SaveSessionRequest>
{
    public SaveSessionRequestValidator()
    {
        RuleFor(x => x.Mode)
            .NotEmpty()
            .Must(m => m is "lesson" or "review")
            .WithMessage("Mode must be lesson or review.");

        RuleFor(x => x.Title).NotEmpty().MaximumLength(120);
        RuleFor(x => x.CurrentIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TotalSteps).InclusiveBetween(0, 200);
        RuleFor(x => x.QueueJson).NotNull().MaximumLength(200_000);
        RuleFor(x => x.ResultsJson).NotNull().MaximumLength(50_000);
    }
}
