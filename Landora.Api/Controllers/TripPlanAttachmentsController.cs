using Landora.Api.Authorization;
using Landora.Api.Models;
using Landora.Api.Services;
using Landora.Api.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Landora.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/trip-plans/{tripPlanId:int}/attachments")]
public sealed class TripPlanAttachmentsController : ControllerBase
{
    private readonly ITripPlanService _tripPlanService;
    private readonly IAuthorizationService _authorizationService;
    private readonly IFileStorage _fileStorage;

    public TripPlanAttachmentsController(
        ITripPlanService tripPlanService,
        IAuthorizationService authorizationService,
        IFileStorage fileStorage)
    {
        _tripPlanService = tripPlanService;
        _authorizationService = authorizationService;
        _fileStorage = fileStorage;
    }

    /// <summary>Upload a private JPEG or PNG attachment to an owned trip plan.</summary>
    /// <response code="201">The attachment was stored and its resource location is returned.</response>
    /// <response code="400">The file is missing, too large, or invalid.</response>
    /// <response code="401">An access token is required or invalid.</response>
    /// <response code="403">The caller is not authorized to access this trip plan.</response>
    /// <response code="404">No trip plan exists with the supplied identifier.</response>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(UploadFileValidator.MaxMultipartRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadFileValidator.MaxMultipartRequestBytes)]
    [ProducesResponseType(typeof(FileUploadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FileUploadResponse>> Upload(
        int tripPlanId,
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        Response.Headers["Cache-Control"] = "private, no-store";
        var tripPlan = _tripPlanService.GetById(tripPlanId);
        if (tripPlan is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Trip plan not found"
            });
        }

        if (!await IsAuthorizedAsync(tripPlan))
        {
            return Forbid();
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
            FileStorageArea.TripPlanAttachments,
            tripPlanId,
            file.FileName,
            validatedUpload.Extension,
            validatedUpload.ContentType,
            file.Length,
            stream,
            cancellationToken);
        var response = ToResponse(storedFile);

        return CreatedAtAction(
            nameof(GetAttachment),
            new { tripPlanId, attachmentId = storedFile.Id },
            response);
    }

    /// <summary>Retrieve a private attachment belonging to an authorized trip plan.</summary>
    /// <response code="200">Returns the attachment with private no-store caching.</response>
    /// <response code="401">An access token is required or invalid.</response>
    /// <response code="403">The caller is not authorized to access this trip plan.</response>
    /// <response code="404">The trip plan or attachment does not exist.</response>
    [HttpGet("{attachmentId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAttachment(
        int tripPlanId,
        Guid attachmentId,
        CancellationToken cancellationToken)
    {
        Response.Headers["Cache-Control"] = "private, no-store";
        var tripPlan = _tripPlanService.GetById(tripPlanId);
        if (tripPlan is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Trip plan not found"
            });
        }

        if (!await IsAuthorizedAsync(tripPlan))
        {
            return Forbid();
        }

        var storedFile = await _fileStorage.GetAsync(
            FileStorageArea.TripPlanAttachments,
            tripPlanId,
            attachmentId,
            cancellationToken);
        if (storedFile is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Attachment not found"
            });
        }

        var stream = await _fileStorage.OpenReadAsync(storedFile, cancellationToken);
        return File(stream, storedFile.ContentType);
    }

    private async Task<bool> IsAuthorizedAsync(TripPlanDto tripPlan)
    {
        var authorization = await _authorizationService.AuthorizeAsync(
            User,
            tripPlan,
            new TripPlanOwnerRequirement());
        return authorization.Succeeded;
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
