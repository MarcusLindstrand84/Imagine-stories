using ImagineStories.Domain.Entities;

namespace ImagineStories.Application.Auth;

public interface IJwtTokenService
{
    string CreateAccessToken(User user);
}