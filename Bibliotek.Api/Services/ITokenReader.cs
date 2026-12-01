using Bibliotek.Api.Models;
namespace Bibliotek.Api.Services;

public interface ITokenReader
{
    TokenInfo? ReadToken(string token);

    Guid? GetUserId(string authHeader);
    string CreateToken(User user, string key);
}