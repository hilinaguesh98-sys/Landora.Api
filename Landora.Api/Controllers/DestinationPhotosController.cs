using Landora.Api.Models;
using Landora.Api.Services;
using Landora.Api.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Landora.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/destinations")]
public sealed class DestinationPhotosController : ControllerBase
{
    private readonly IDestinationService _destinationService;
    private readonly IFileStorage _fileStorage;

    public DestinationPhotosController(
        IDestinationService destinationService,
        IFileStorage fileStorage)
    {
        _destinationService = destinationService;
        _fileStorage = fileStorage;
    }

    /// <summary>Upload a JPEG or PNG photo for a destination.</summary>
    /// <response code="201">The photo was stored and its resource location is returned.</response>
    /// <response code="400">The file is missing, too large, or invalid.</response>
    /// <response code="401">An access token is required or invalid.</response>
    /// <response code="403">The caller is not a tourism editor or administrator.</response>
    /// <response code="404">No destination exists with the supplied identifier.</response>
    [HttpPost("{destinationId:int}/photos")]
    [Authorize(Roles = "TourismEditor,Administrator")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(UploadFileValidator.MaxMultipartRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadFileValidator.MaxMultipartRequestBytes)]
    [ProducesResponseType(typeof(FileUploadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FileUploadResponse>> Upload(
        int destinationId,
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        var destination = _destinationService.GetById(destinationId);
        if (destination is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Destination not found"
            });
        }

        if (file is null)
        {
            return InvalidUpload("A file is required.");
        }

        await using var stream = file.OpenReadStream();
        var validation = await UploadFileValidator.ValidateAsync(file, stream, cancellationToken);
        if (!validation.IsValid)
        {
            return InvalidUpload(validation.Error!);
        }

        var validatedUpload = validation.Upload!;
        var storedFile = await _fileStorage.SaveAsync(
            FileStorageArea.DestinationPhotos,
            destinationId,
            file.FileName,
            validatedUpload.Extension,
            validatedUpload.ContentType,
            file.Length,
            stream,
            cancellationToken);
        var response = ToResponse(storedFile);

        return CreatedAtAction(
            nameof(GetPhoto),
            new { destinationId, photoId = storedFile.Id },
            response);
    }

    /// <summary>Retrieve a photo belonging to a publicly readable destination.</summary>
    /// <response code="200">Returns the photo with public caching enabled for seven days.</response>
    /// <response code="404">The destination or photo does not exist.</response>
    [HttpGet("{destinationId:int}/photos/{photoId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(
        int destinationId,
        Guid photoId,
        CancellationToken cancellationToken)
    {
        if (_destinationService.GetById(destinationId) is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Destination not found"
            });
        }

        var storedFile = await _fileStorage.GetAsync(
            FileStorageArea.DestinationPhotos,
            destinationId,
            photoId,
            cancellationToken);
        if (storedFile is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Photo not found"
            });
        }

        var stream = await _fileStorage.OpenReadAsync(storedFile, cancellationToken);
        Response.Headers["Cache-Control"] = "public, max-age=604800";
        return File(stream, storedFile.ContentType);
    }

    private BadRequestObjectResult InvalidUpload(string detail) =>
        BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid file upload",
            Detail = detail
        });

    private static FileUploadResponse ToResponse(StoredFile file) =>
        new(file.Id, file.OriginalFileName, file.ContentType, file.Length);
}
