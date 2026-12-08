namespace DailyTaskManager.Web.Infrastructure.Storage;

public static class StorageServiceCollectionExtensions
{
    /// <summary>File storage for attachments: the local disk, folder from the "FileStorage" settings.</summary>
    public static IServiceCollection AddFileStorage(this IServiceCollection services)
    {
        services.AddOptions<FileStorageOptions>()
            .BindConfiguration(FileStorageOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Singleton: it only knows a folder path, it keeps no per-request state.
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        return services;
    }
}
