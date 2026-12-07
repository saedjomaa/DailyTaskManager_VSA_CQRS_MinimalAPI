using FluentValidation;

namespace DailyTaskManager.Web.Features.Server.GetServerTime;

/// <summary>The validation rules. They run in ValidationDecorator, BEFORE the handler.</summary>
public sealed class GetServerTimeQueryValidator : AbstractValidator<GetServerTimeQuery>
{
    public GetServerTimeQueryValidator()
    {
        RuleFor(query => query.TimeZone)
            .MaximumLength(100)
            .Must(BeAKnownTimeZone).WithMessage("Unknown time zone '{PropertyValue}'.")
            .When(query => !string.IsNullOrWhiteSpace(query.TimeZone));
    }

    private static bool BeAKnownTimeZone(string? id) => TimeZoneInfo.TryFindSystemTimeZoneById(id!, out _);
}
