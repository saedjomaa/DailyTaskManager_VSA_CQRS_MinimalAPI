namespace DailyTaskManager.Web.Infrastructure.Storage;

/// <summary>
/// Where uploaded files are kept. Handlers only see this interface, so moving the files from the local
/// disk to e.g. Azure Blob Storage later means writing one new class, not changing the slices.
/// The names are always our own safe names (Attachment.StoredFileName), never the user's file name.
/// </summary>
public interface IFileStorage
{
    Task SaveAsync(string storedFileName, Stream content, CancellationToken cancellationToken);

    /// <summary>Opens the file for reading, or returns null when it doesn't exist (any more).</summary>
    Stream? OpenRead(string storedFileName);

    void Delete(string storedFileName);
}
