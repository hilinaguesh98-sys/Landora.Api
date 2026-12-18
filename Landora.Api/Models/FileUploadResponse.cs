namespace Landora.Api.Models;

/// <summary>Metadata returned after a file has been uploaded.</summary>
public sealed record FileUploadResponse(
    Guid Id,
    string OriginalFileName,
    string ContentType,
    long Length);
