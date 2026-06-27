using ImagineStories.Application.Auth.Models;

namespace ImagineStories.Application.Auth;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterCommand command, CancellationToken ct = default);

    Task<AuthResultDto> LoginAsync(LoginCommand command, CancellationToken ct = default);
}