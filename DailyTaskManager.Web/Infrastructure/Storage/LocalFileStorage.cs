using Microsoft.Extensions.Options;

namespace DailyTaskManager.Web.Infrastructure.Storage;

/// <summary>Keeps uploaded files in a folder on the server's disk (FileStorageOptions.RootPath).</summary>
internal sealed class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(IOptions<FileStorageOptions> options, IWebHostEnvironment environment)
    {
        // Path.Combine keeps an absolute RootPath as it is, and puts a relative one under the project folder.
        _rootPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, options.Value.RootPath));
        Directory.CreateDirectory(_rootPath);
    }

    public async Task SaveAsync(string storedFileName, Stream content, CancellationToken cancellationToken)
    {
        // FileMode.CreateNew: never overwrite an existing file (the names are new Guids, so it never should).
        await using var file = new FileStream(GetPath(storedFileName), FileMode.CreateNew, FileAccess.Write);
        await content.CopyToAsync(file, cancellationToken);
    }

    public Stream? OpenRead(string storedFileName)
    {
        var path = GetPath(storedFileName);
        return File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920, useAsync: true)
            : null;
    }

    public void Delete(string storedFileName)
    {
        var path = GetPath(storedFileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    /// <summary>
    /// Builds the full path and makes sure it stays inside the root folder. Our names are Guids, so this can't
    /// happen today; the check protects against a future bug that passes something like "..\..\appsettings.json".
    /// </summary>
    private string GetPath(string storedFileName)
    {
        var path = Path.GetFullPath(Path.Combine(_rootPath, storedFileName));
        if (!path.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Stored file name points outside the storage folder.");
        }

        return path;
    }
}
