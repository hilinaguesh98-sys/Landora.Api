using System.Collections.Concurrent;
using Landora.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace Landora.Api.Services;

public sealed class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, User> _users = new(StringComparer.Ordinal);

    public InMemoryUserStore(IPasswordHasher<User> passwordHasher)
    {
        SeedUser(
            "hana@gmail.com",
            UserRole.Visitor,
            "1234",
            passwordHasher);
        SeedUser(
            "admin@gmail.com",
            UserRole.TourismEditor,
            "1234",
            passwordHasher);
        SeedUser(
            "administrator@gmail.com",
            UserRole.Administrator,
            "1234",
            passwordHasher);
    }

    public User? FindByEmail(string email) =>
        _users.TryGetValue(NormalizeEmail(email), out var user) ? user : null;

    public bool TryAdd(User user) =>
        _users.TryAdd(NormalizeEmail(user.Email), user);

    public static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();

    private void SeedUser(
        string email,
        UserRole role,
        string password,
        IPasswordHasher<User> passwordHasher)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = NormalizeEmail(email),
            PasswordHash = string.Empty,
            Role = role
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);

        if (!_users.TryAdd(user.Email, user))
        {
            throw new InvalidOperationException($"Seeded email for role {role} is duplicated.");
        }
    }
}
