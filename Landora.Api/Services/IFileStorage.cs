namespace Landora.Api.Services;

public interface IFileStorage
{
    Task<StoredFile> SaveAsync(
        FileStorageArea area,
        int resourceId,
        string originalFileName,
        string extension,
        string contentType,
        long length,
        Stream content,
        CancellationToken cancellationToken);

    Task<StoredFile?> GetAsync(
        FileStorageArea area,
        int resourceId,
        Guid fileId,
        CancellationToken cancellationToken);

    Task<Stream> OpenReadAsync(StoredFile file, CancellationToken cancellationToken);
}
