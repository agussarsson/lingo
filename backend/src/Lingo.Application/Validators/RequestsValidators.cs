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
        RuleFor(x => x.MeaningMissedKeys)
            .Must(list => list is null || list.Count <= 100)
            .WithMessage("Too many missed word keys.");
        RuleForEach(x => x.MeaningMissedKeys)
            .MaximumLength(64)
            .When(x => x.MeaningMissedKeys is not null);
        RuleFor(x => x.MeaningSucceededKeys)
            .Must(list => list is null || list.Count <= 100)
            .WithMessage("Too many succeeded word keys.");
        RuleForEach(x => x.MeaningSucceededKeys)
            .MaximumLength(64)
            .When(x => x.MeaningSucceededKeys is not null);
    }
}

public sealed class CompleteReviewRequestValidator : AbstractValidator<CompleteReviewRequest>
{
    public CompleteReviewRequestValidator()
    {
        RuleFor(x => x.Answers)
            .NotNull()
            .Must(a => a.Count <= 50)
            .WithMessage("Too many review answers in a single submission.");
        RuleForEach(x => x.Answers).ChildRules(a =>
        {
            a.RuleFor(r => r.SrsKey).NotEmpty().MaximumLength(64);
        });
        RuleFor(x => x.ExtraMeaningMissedKeys)
            .Must(list => list is null || list.Count <= 50)
            .WithMessage("Too many missed word keys.");
        RuleForEach(x => x.ExtraMeaningMissedKeys)
            .MaximumLength(64)
            .When(x => x.ExtraMeaningMissedKeys is not null);
    }
}

public sealed class UpdateConceptStateRequestValidator : AbstractValidator<UpdateConceptStateRequest>
{
    public UpdateConceptStateRequestValidator()
    {
        RuleFor(x => x.ConceptId)
            .MaximumLength(64)
            .When(x => !string.IsNullOrEmpty(x.ConceptId));
        RuleFor(x => x.SetCurrentIndex)
            .InclusiveBetween(0, 500)
            .When(x => x.SetCurrentIndex.HasValue);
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
