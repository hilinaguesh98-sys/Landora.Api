using System.Globalization;
using System.Text.Json;

namespace Landora.Api.Services;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage()
    {
        var localDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localDataPath))
        {
            throw new InvalidOperationException("The local application data directory is unavailable.");
        }

        _rootPath = Path.Combine(localDataPath, "Landora.Api", "uploads");
    }

    public async Task<StoredFile> SaveAsync(
        FileStorageArea area,
        int resourceId,
        string originalFileName,
        string extension,
        string contentType,
        long length,
        Stream content,
        CancellationToken cancellationToken)
    {
        if (extension is not (".jpg" or ".jpeg" or ".png"))
        {
            throw new ArgumentException("The file extension is not supported.", nameof(extension));
        }

        var id = Guid.NewGuid();
        var storedFile = new StoredFile(
            id,
            area,
            resourceId,
            GetSafeOriginalFileName(originalFileName),
            contentType,
            extension,
            length);
        var directory = GetDirectoryPath(area, resourceId);
        Directory.CreateDirectory(directory);

        var contentPath = GetContentPath(directory, storedFile);
        await using (var fileStream = new FileStream(
            contentPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan))
        {
            await content.CopyToAsync(fileStream, cancellationToken);
        }

        var metadataPath = GetMetadataPath(directory, id);
        await using (var metadataStream = new FileStream(
            metadataPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            4096,
            FileOptions.Asynchronous))
        {
            await JsonSerializer.SerializeAsync(metadataStream, storedFile, cancellationToken: cancellationToken);
        }

        return storedFile;
    }

    public async Task<StoredFile?> GetAsync(
        FileStorageArea area,
        int resourceId,
        Guid fileId,
        CancellationToken cancellationToken)
    {
        var directory = GetDirectoryPath(area, resourceId);
        var metadataPath = GetMetadataPath(directory, fileId);
        if (!File.Exists(metadataPath))
        {
            return null;
        }

        await using var metadataStream = new FileStream(
            metadataPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            4096,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        var storedFile = await JsonSerializer.DeserializeAsync<StoredFile>(
            metadataStream,
            cancellationToken: cancellationToken);

        return storedFile is not null
            && storedFile.Id == fileId
            && storedFile.Area == area
            && storedFile.ResourceId == resourceId
            ? storedFile
            : null;
    }

    public Task<Stream> OpenReadAsync(StoredFile file, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var directory = GetDirectoryPath(file.Area, file.ResourceId);
        Stream stream = new FileStream(
            GetContentPath(directory, file),
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Task.FromResult(stream);
    }

    private string GetDirectoryPath(FileStorageArea area, int resourceId)
    {
        var areaName = area switch
        {
            FileStorageArea.DestinationPhotos => "destination-photos",
            FileStorageArea.TripPlanAttachments => "trip-plan-attachments",
            _ => throw new ArgumentOutOfRangeException(nameof(area), area, "Unknown file storage area.")
        };

        return Path.Combine(
            _rootPath,
            areaName,
            resourceId.ToString(CultureInfo.InvariantCulture));
    }

    private static string GetContentPath(string directory, StoredFile file) =>
        Path.Combine(directory, $"{file.Id:N}{file.Extension}");

    private static string GetMetadataPath(string directory, Guid id) =>
        Path.Combine(directory, $"{id:N}.json");

    private static string GetSafeOriginalFileName(string originalFileName)
    {
        var normalized = originalFileName.Replace('\\', '/');
        var separator = normalized.LastIndexOf('/');
        var fileName = separator >= 0 ? normalized[(separator + 1)..] : normalized;
        return string.IsNullOrWhiteSpace(fileName) ? "upload" : fileName;
    }
}
