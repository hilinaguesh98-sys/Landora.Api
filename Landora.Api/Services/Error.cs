namespace Landora.Api.Services;

public sealed record Error(string Code, int StatusCode, string Message)
{
    public static Error DestinationNotFound(int id) =>
        new("DESTINATION_NOT_FOUND", 404, $"Destination {id} was not found.");

    public static Error DestinationUnavailable(int id) =>
        new("DESTINATION_UNAVAILABLE", 409, $"Destination {id} is not available for trip planning.");

    public static Error AmountInvalid(string message) =>
        new("AMOUNT_INVALID", 400, message);

    public static Error TripPlanNotFound(int id) =>
        new("TRIP_PLAN_NOT_FOUND", 404, $"Trip plan {id} was not found.");

    public static Error UserAlreadyRegistered =>
        new("USER_ALREADY_REGISTERED", 409, "An account with that email address is already registered.");

    public static Error InvalidCredentials =>
        new("INVALID_CREDENTIALS", 401, "The email address or password is incorrect.");
}
