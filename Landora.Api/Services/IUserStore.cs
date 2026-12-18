using Landora.Api.Models;

namespace Landora.Api.Services;

public interface IUserStore
{
    User? FindByEmail(string email);
    bool TryAdd(User user);
}
