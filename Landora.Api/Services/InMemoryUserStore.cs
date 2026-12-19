using System.Collections.Concurrent;
using Landora.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace Landora.Api.Services;

public sealed class InMemoryUserStore : IUserStore
{
    public static readonly Guid VisitorOneId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid VisitorTwoId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private readonly ConcurrentDictionary<string, User> _users = new(StringComparer.Ordinal);

    public InMemoryUserStore(IPasswordHasher<User> passwordHasher)
    {
        SeedUser(
            VisitorOneId,
            "hana@gmail.com",
            UserRole.Visitor,
            "1234",
            passwordHasher);
        SeedUser(
            VisitorTwoId,
            "marie@gmail.com",
            UserRole.Visitor,
            "1234",
            passwordHasher);
        SeedUser(
            Guid.Parse("33333333-3333-3333-3333-333333333333"),
            "admin@gmail.com",
            UserRole.TourismEditor,
            "1234",
            passwordHasher);
        SeedUser(
            Guid.Parse("44444444-4444-4444-4444-444444444444"),
            "administrator@gmail.com",
            UserRole.Administrator,
            "1234",
            passwordHasher);
    }

    public User? FindByEmail(string email) =>
        _users.TryGetValue(NormalizeEmail(email), out var user) ? user : null;

    public User? FindById(Guid id) =>
        _users.Values.FirstOrDefault(user => user.Id == id);

    public bool TryAdd(User user) =>
        _users.TryAdd(NormalizeEmail(user.Email), user);

    public static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();

    private void SeedUser(
        Guid id,
        string email,
        UserRole role,
        string password,
        IPasswordHasher<User> passwordHasher)
    {
        var user = new User
        {
            Id = id,
            Name = id == VisitorOneId
                ? "<b>Hana</b>"
                : id == VisitorTwoId
                    ? "Marie"
                    : email.Split('@')[0],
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
