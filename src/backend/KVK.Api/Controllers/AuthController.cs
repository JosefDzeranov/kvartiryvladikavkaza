using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using KVK.Api.Configuration;
using KVK.Api.Contracts;
using KVK.Api.Data;
using KVK.Api.Domain.Entities;
using KVK.Api.Domain.Enums;
using KVK.Api.Services;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    AppDbContext db,
    ITokenService tokenService,
    IOptions<JwtOptions> jwtOptions) : ControllerBase
{
    private readonly PasswordHasher<UserAccount> _hasher = new();
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email && x.IsActive);
        if (user is null)
        {
            return Unauthorized();
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized();
        }

        var accessToken = tokenService.GenerateAccessToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes);

        db.RefreshTokens.Add(new RefreshToken
        {
            UserAccountId = user.Id,
            Token = refreshToken,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays)
        });
        await db.SaveChangesAsync();

        return new AuthResponse(accessToken, refreshToken, expiresAt, user.Role.ToString(), user.FullName);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshRequest request)
    {
        var token = await db.RefreshTokens
            .Include(x => x.UserAccount)
            .FirstOrDefaultAsync(x => x.Token == request.RefreshToken && !x.IsRevoked);

        if (token is null || token.ExpiresAtUtc <= DateTime.UtcNow || token.UserAccount is null)
        {
            return Unauthorized();
        }

        token.IsRevoked = true;

        var accessToken = tokenService.GenerateAccessToken(token.UserAccount);
        var refreshToken = tokenService.GenerateRefreshToken();

        db.RefreshTokens.Add(new RefreshToken
        {
            UserAccountId = token.UserAccountId,
            Token = refreshToken,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays)
        });

        await db.SaveChangesAsync();

        return new AuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes),
            token.UserAccount.Role.ToString(),
            token.UserAccount.FullName);
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<ActionResult> Logout(RefreshRequest request)
    {
        var token = await db.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == request.RefreshToken && !x.IsRevoked);

        if (token is not null)
        {
            token.IsRevoked = true;
            await db.SaveChangesAsync();
        }

        return Ok();
    }

    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email))
        {
            return Conflict("User with this email already exists.");
        }

        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
        {
            role = UserRole.Agent;
        }

        var user = new UserAccount
        {
            Email = email,
            FullName = request.FullName,
            Role = role,
            IsActive = true
        };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Me), null);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<object>> Me()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(sub, out var userId))
        {
            return Unauthorized();
        }

        var user = await db.Users.FindAsync(userId);
        if (user is null)
        {
            return Unauthorized();
        }

        return new { user.Id, user.Email, user.FullName, Role = user.Role.ToString() };
    }
}
