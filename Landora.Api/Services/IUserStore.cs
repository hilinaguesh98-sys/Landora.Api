using Landora.Api.Models;

namespace Landora.Api.Services;

public interface IUserStore
{
    User? FindByEmail(string email);
    User? FindById(Guid id);
    bool TryAdd(User user);
}
