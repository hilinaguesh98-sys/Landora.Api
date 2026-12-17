using Landora.Api.Models;
using Landora.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Landora.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Register a visitor account using an Ethiopian mobile number.</summary>
    /// <param name="request">The mobile number and password for the new visitor account.</param>
    /// <response code="201">The account was created without returning its password or hash.</response>
    /// <response code="400">The submitted mobile number or password is invalid.</response>
    /// <response code="409">An account with that mobile number already exists.</response>
    [HttpPost("register")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<UserResponse> Register(RegisterRequest request)
    {
        var result = _authService.Register(request);
        if (result.Error is { } error)
        {
            return ToProblem(error);
        }

        var user = result.Value
            ?? throw new InvalidOperationException("A successful registration result must contain a user.");
        var response = new UserResponse(user.Id, user.MobileNumber, user.Role);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>Authenticate a user and issue a short-lived access token and opaque refresh token.</summary>
    /// <param name="request">The user's Ethiopian mobile number and password.</param>
    /// <response code="200">Returns access and refresh tokens with their expiration times.</response>
    /// <response code="400">The submitted mobile number or password is invalid.</response>
    /// <response code="401">The mobile number or password is incorrect.</response>
    [HttpPost("login")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<AuthTokenResponse> Login(LoginRequest request)
    {
        var result = _authService.Login(request);
        if (result.Error is { } error)
        {
            return ToProblem(error);
        }

        var response = result.Value
            ?? throw new InvalidOperationException("A successful login result must contain tokens.");

        return Ok(response);
    }

    private ObjectResult ToProblem(Error error)
    {
        var result = Problem(error.Message, statusCode: error.StatusCode, title: error.Code);
        if (result.Value is ProblemDetails problem)
        {
            problem.Extensions["code"] = error.Code;
        }

        return result;
    }
}
