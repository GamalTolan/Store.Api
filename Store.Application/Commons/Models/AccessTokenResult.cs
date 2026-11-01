namespace Store.Application.Commons.Models;

public record AccessTokenResult(string AccessToken, DateTime ExpireAt)
{
}
