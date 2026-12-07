using DailyTaskManager.Web.Domain;
using FluentValidation;

namespace DailyTaskManager.Web.Features.Tasks;

/// <summary>Validation rules shared by the CreateTask and UpdateTask slices, so the two never disagree.</summary>
internal static class TaskRules
{
    public const int MaximumTagsPerTask = 10;

    public static IRuleBuilderOptions<T, string> ValidTaskTitle<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(TaskItem.MaximumTitleLength);

    public static IRuleBuilderOptions<T, string?> ValidTaskDescription<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(TaskItem.MaximumDescriptionLength);

    /// <summary>
    /// The JSON converter already rejects unknown names ("Urgent"), but a number such as 7 would still
    /// become (TaskPriority)7. IsInEnum stops that.
    /// </summary>
    public static IRuleBuilderOptions<T, TaskPriority?> ValidTaskPriority<T>(this IRuleBuilder<T, TaskPriority?> rule) =>
        rule.IsInEnum();

    /// <summary>Optional list of the caller's tag ids. Whether they exist is checked by the handler (needs the database).</summary>
    public static IRuleBuilderOptions<T, IReadOnlyList<Guid>?> ValidTaskTagIds<T>(this IRuleBuilder<T, IReadOnlyList<Guid>?> rule) =>
        rule.Must(tagIds => tagIds is null || tagIds.Count <= MaximumTagsPerTask)
            .WithMessage($"A task can have at most {MaximumTagsPerTask} tags.");
}
