using System.Text.RegularExpressions;
using DailyTaskManager.Web.Domain;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Projects;

/// <summary>
/// Validation rules shared by the CreateProject and UpdateProject slices, so the two never disagree.
/// This is not a slice calling another slice: it is a small helper that belongs to the Projects feature.
/// </summary>
internal static partial class ProjectRules
{
    public static IRuleBuilderOptions<T, string> ValidProjectName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(Project.MaximumNameLength);

    public static IRuleBuilderOptions<T, string?> ValidProjectDescription<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(Project.MaximumDescriptionLength);

    /// <summary>Optional: null or empty → the entity uses Project.DefaultColor. When given it must look like "#3b82f6".</summary>
    public static IRuleBuilderOptions<T, string?> ValidProjectColor<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(color => string.IsNullOrWhiteSpace(color) || HexColor().IsMatch(color))
            .WithMessage("Color must be a hex color like #3b82f6.");

    [GeneratedRegex("^#[0-9a-fA-F]{6}$")]
    private static partial Regex HexColor();
}
