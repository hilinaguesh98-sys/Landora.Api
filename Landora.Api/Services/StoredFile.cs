namespace Landora.Api.Services;

public sealed record StoredFile(
    Guid Id,
    FileStorageArea Area,
    int ResourceId,
    string OriginalFileName,
    string ContentType,
    string Extension,
    long Length);
