using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DailyTaskManager.Web.Infrastructure.Data;

/// <summary>
/// SQLite stores a DateTime as plain text ("2026-12-07 22:19:56.05") and forgets its Kind (Utc / Local).
/// Read back, it comes out as Kind = Unspecified, so the JSON has no "Z" ("2026-12-07T22:19:56") and the
/// browser thinks it is local time — hours off.
///
/// This converter changes nothing when SAVING (all our DateTimes are already UTC: "...Utc" properties),
/// and when READING it marks the value as UTC, so the JSON gets the "Z": "2026-12-07T22:19:56Z".
/// No migration is needed: the column type and the stored text stay the same.
/// </summary>
public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    toDatabase => toDatabase,
    fromDatabase => DateTime.SpecifyKind(fromDatabase, DateTimeKind.Utc));
