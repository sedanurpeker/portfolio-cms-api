using FluentValidation;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Projects.Commands.CreateProject;

/// <summary>
/// Field-level input validation, run at the boundary by ValidationBehavior before
/// the handler executes. Limits are read from Project's own constants rather than
/// repeated as separate numbers here — see the class remarks on CreateProjectCommand
/// for why this validator's checks coexist with (and don't replace) Project.Create's
/// own domain-level checks.
/// </summary>
public sealed class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
                .WithMessage("Title is required.")
            .MaximumLength(Project.TitleMaxLength)
                .WithMessage($"Title cannot exceed {Project.TitleMaxLength} characters.");

        RuleFor(x => x.Tagline)
            .MaximumLength(Project.TaglineMaxLength)
                .WithMessage($"Tagline cannot exceed {Project.TaglineMaxLength} characters.")
            .When(x => x.Tagline is not null);

        RuleFor(x => x.Description)
            .MaximumLength(Project.DescriptionMaxLength)
                .WithMessage($"Description cannot exceed {Project.DescriptionMaxLength} characters.")
            .When(x => x.Description is not null);
    }
}
