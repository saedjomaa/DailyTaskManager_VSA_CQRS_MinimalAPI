using System.ComponentModel.DataAnnotations;

namespace DailyTaskManager.Web.Infrastructure.Storage;

/// <summary>Settings from the "FileStorage" section of appsettings.json.</summary>
public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorage";

    /// <summary>
    /// Folder for uploaded files. A relative path is relative to the project folder (ContentRootPath),
    /// e.g. "App_Data/attachments". Never inside wwwroot: files there could be downloaded by anyone.
    /// </summary>
    [Required]
    public string RootPath { get; init; } = "App_Data/attachments";
}
