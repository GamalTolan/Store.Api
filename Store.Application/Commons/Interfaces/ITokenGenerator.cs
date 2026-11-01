using Store.Application.Commons.Models;

namespace Store.Application.Commons.Interfaces;

public interface ITokenGenerator
{
    AccessTokenResult GenerateToken(Guid userId, string email, string? displayName, IEnumerable<string> roles);
}
