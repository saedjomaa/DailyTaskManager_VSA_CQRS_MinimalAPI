using System.Text.RegularExpressions;
using DailyTaskManager.Web.Domain;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Tags.CreateTag;

/// <summary>
/// Only one slice creates tags (there is no UpdateTag), so the rules live here and not in a shared TagRules.
/// Whether the name is already taken needs the database → checked by the handler.
/// </summary>
public sealed partial class CreateTagCommandValidator : AbstractValidator<CreateTagCommand>
{
    public CreateTagCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(Tag.MaximumNameLength);

        // Optional: empty → Tag.DefaultColor (gray).
        RuleFor(command => command.Color)
            .Must(color => string.IsNullOrWhiteSpace(color) || HexColor().IsMatch(color))
            .WithMessage("Color must be a hex color like #ef4444.");
    }

    [GeneratedRegex("^#[0-9a-fA-F]{6}$")]
    private static partial Regex HexColor();
}
