using System.Collections.Concurrent;
using Landora.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace Landora.Api.Services;

public sealed class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, User> _users = new(StringComparer.Ordinal);

    public InMemoryUserStore(
        IConfiguration configuration,
        IPasswordHasher<User> passwordHasher)
    {
        SeedUser(
            "0911111111",
            UserRole.Visitor,
            "SeedUsers:VisitorPassword",
            configuration,
            passwordHasher);
        SeedUser(
            "0912222222",
            UserRole.TourismEditor,
            "SeedUsers:TourismEditorPassword",
            configuration,
            passwordHasher);
        SeedUser(
            "0913333333",
            UserRole.Administrator,
            "SeedUsers:AdministratorPassword",
            configuration,
            passwordHasher);
    }

    public User? FindByMobileNumber(string mobileNumber) =>
        _users.TryGetValue(NormalizeMobileNumber(mobileNumber), out var user) ? user : null;

    public bool TryAdd(User user) =>
        _users.TryAdd(NormalizeMobileNumber(user.MobileNumber), user);

    public static string NormalizeMobileNumber(string mobileNumber) =>
        mobileNumber.StartsWith("09", StringComparison.Ordinal)
            ? $"+2519{mobileNumber[2..]}"
            : mobileNumber.StartsWith("07", StringComparison.Ordinal)
                ? $"+2517{mobileNumber[2..]}"
                : mobileNumber;

    private void SeedUser(
        string mobileNumber,
        UserRole role,
        string passwordConfigurationKey,
        IConfiguration configuration,
        IPasswordHasher<User> passwordHasher)
    {
        var password = configuration[passwordConfigurationKey];
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                $"Missing local user secret '{passwordConfigurationKey}'. Set it with dotnet user-secrets.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            MobileNumber = NormalizeMobileNumber(mobileNumber),
            PasswordHash = string.Empty,
            Role = role
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);

        if (!_users.TryAdd(user.MobileNumber, user))
        {
            throw new InvalidOperationException($"Seeded mobile number for role {role} is duplicated.");
        }
    }
}
