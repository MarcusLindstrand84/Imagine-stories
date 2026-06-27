using ImagineStories.Application.Auth.Models;
using ImagineStories.Application.Common;
using ImagineStories.Application.Common.Exceptions;
using ImagineStories.Application.Options;
using ImagineStories.Domain.Entities;
using ImagineStories.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ImagineStories.Application.Auth;

public class AuthService(
    IAppDbContext db,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IOptions<CreditsOptions> creditsOptions) : IAuthService
{
    public async Task<AuthResultDto> RegisterAsync(RegisterCommand command, CancellationToken ct = default)
    {
        ValidateCredentials(command.Email, command.Password);

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        if (await db.Users.AnyAsync(u => u.Email == normalizedEmail, ct))
        {
            throw new ConflictException("E-postadressen är redan registrerad.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(command.Password),
            CreatedAt = DateTimeOffset.UtcNow,
            SubscriptionTier = SubscriptionTier.Free,
            CreditsRemaining = creditsOptions.Value.FreeTierInitialCredits
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return CreateResult(user);
    }

    public async Task<AuthResultDto> LoginAsync(LoginCommand command, CancellationToken ct = default)
    {
        ValidateCredentials(command.Email, command.Password);

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

        if (user is null || !passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            throw new ValidationException("Ogiltig e-post eller lösenord.");
        }

        return CreateResult(user);
    }

    private AuthResultDto CreateResult(User user) =>
        new(
            user.Id,
            user.Email,
            jwtTokenService.CreateAccessToken(user),
            user.CreditsRemaining);

    private static void ValidateCredentials(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ValidationException("Ogiltig e-postadress.");
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            throw new ValidationException("Lösenord måste vara minst 8 tecken.");
        }
    }
}