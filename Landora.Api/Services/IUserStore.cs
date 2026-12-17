using Landora.Api.Models;

namespace Landora.Api.Services;

public interface IUserStore
{
    User? FindByMobileNumber(string mobileNumber);
    bool TryAdd(User user);
}
