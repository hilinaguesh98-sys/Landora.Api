using Microsoft.AspNetCore.Http;

namespace Landora.Api.Validation;

public sealed record ValidatedUpload(string Extension, string ContentType);

public sealed record UploadValidationResult(ValidatedUpload? Upload, string? Error)
{
    public bool IsValid => Upload is not null;
}

public static class UploadFileValidator
{
    public const long MaxFileBytes = 5 * 1024 * 1024;
    public const long MaxMultipartRequestBytes = MaxFileBytes + (64 * 1024);
    private const int MaxOriginalFileNameLength = 255;

    private static readonly IReadOnlyDictionary<string, AllowedFileType> AllowedFileTypes =
        new Dictionary<string, AllowedFileType>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = new("image/jpeg", [0xFF, 0xD8, 0xFF]),
            [".jpeg"] = new("image/jpeg", [0xFF, 0xD8, 0xFF]),
            [".png"] = new("image/png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])
        };

    public static async Task<UploadValidationResult> ValidateAsync(
        IFormFile file,
        Stream stream,
        CancellationToken cancellationToken)
    {
        if (file.Length is <= 0 or > MaxFileBytes)
        {
            return Invalid("The file must be between 1 byte and 5 megabytes.");
        }

        if (file.FileName.Length > MaxOriginalFileNameLength)
        {
            return Invalid("The original file name is too long.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedFileTypes.TryGetValue(extension, out var fileType))
        {
            return Invalid("Only JPEG and PNG files are allowed.");
        }

        if (!string.Equals(file.ContentType.Trim(), fileType.ContentType, StringComparison.OrdinalIgnoreCase))
        {
            return Invalid("The declared content type does not match the file extension.");
        }

        if (!stream.CanSeek)
        {
            return Invalid("The uploaded file stream cannot be rewound.");
        }

        var signature = new byte[fileType.Signature.Length];
        var bytesRead = 0;
        try
        {
            while (bytesRead < signature.Length)
            {
                var read = await stream.ReadAsync(
                    signature.AsMemory(bytesRead),
                    cancellationToken);
                if (read == 0)
                {
                    break;
                }

                bytesRead += read;
            }
        }
        finally
        {
            stream.Position = 0;
        }

        if (bytesRead != fileType.Signature.Length
            || !signature.AsSpan().SequenceEqual(fileType.Signature))
        {
            return Invalid("The file signature does not match the declared file type.");
        }

        return new UploadValidationResult(
            new ValidatedUpload(extension.ToLowerInvariant(), fileType.ContentType),
            null);
    }

    private static UploadValidationResult Invalid(string message) =>
        new(null, message);

    private sealed record AllowedFileType(string ContentType, byte[] Signature);
}
