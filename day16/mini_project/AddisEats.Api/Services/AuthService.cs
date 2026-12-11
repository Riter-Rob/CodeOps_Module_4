using Microsoft.AspNetCore.Identity;
using AddisEats.Api.Common;
using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IAuthService
{
    Result<AuthResponseDto> Register(RegisterRequest req);
    Result<AuthResponseDto> Login(LoginRequest req);
    Result<AuthResponseDto> Refresh(string refreshToken);
    Result<bool> Logout(string refreshToken);
    User? GetUserById(int id);
}

public class AuthService : IAuthService
{
    private readonly List<User> _users = SeedData.GetUsers();
    private readonly List<RefreshToken> _refreshTokens = new();
    private readonly PasswordHasher<User> _hasher = new();
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(ITokenService tokenService, ILogger<AuthService> logger)
    {
        _tokenService = tokenService;
        _logger = logger;
    }

    public User? GetUserById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public Result<AuthResponseDto> Register(RegisterRequest req)
    {
        if (_users.Any(u => u.Phone == req.Phone))
        {
            _logger.LogWarning("Registration failed: phone already registered");
            return Result<AuthResponseDto>.Fail("PHONE_EXISTS", "A user with this phone number already exists.", 409);
        }

        int newId = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
        var user = new User
        {
            Id = newId,
            Phone = req.Phone,
            FullName = req.FullName,
            Role = "Customer",
            CreatedAtUtc = DateTime.UtcNow
        };
        user.PasswordHash = _hasher.HashPassword(user, req.Password);

        _users.Add(user);

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id);
        _refreshTokens.Add(refreshToken);

        _logger.LogInformation("User {UserId} registered successfully with role {Role}", user.Id, user.Role);

        var response = new AuthResponseDto(
            accessToken,
            refreshToken.Token,
            "Bearer",
            900,
            user.ToDto()
        );

        return Result<AuthResponseDto>.Ok(response);
    }

    public Result<AuthResponseDto> Login(LoginRequest req)
    {
        var user = _users.FirstOrDefault(u => u.Phone == req.Phone);
        if (user is null)
        {
            _logger.LogWarning("Login attempt failed: user not found");
            return Result<AuthResponseDto>.Fail("INVALID_CREDENTIALS", "Invalid phone number or password.", 401);
        }

        var verifyResult = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Login attempt failed: invalid password for user {UserId}", user.Id);
            return Result<AuthResponseDto>.Fail("INVALID_CREDENTIALS", "Invalid phone number or password.", 401);
        }

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id);
        _refreshTokens.Add(refreshToken);

        _logger.LogInformation("User {UserId} logged in successfully", user.Id);

        var response = new AuthResponseDto(
            accessToken,
            refreshToken.Token,
            "Bearer",
            900,
            user.ToDto()
        );

        return Result<AuthResponseDto>.Ok(response);
    }

    public Result<AuthResponseDto> Refresh(string refreshTokenStr)
    {
        var existingToken = _refreshTokens.FirstOrDefault(t => t.Token == refreshTokenStr);
        if (existingToken is null)
        {
            _logger.LogWarning("Refresh failed: token not found");
            return Result<AuthResponseDto>.Fail("INVALID_TOKEN", "Invalid refresh token.", 401);
        }

        if (existingToken.RevokedUtc != null)
        {
            _logger.LogWarning("Token reuse detected for user {UserId}! Revoking entire token chain.", existingToken.UserId);
            // Revoke all tokens for this user because a previously revoked token was presented (theft detection)
            foreach (var t in _refreshTokens.Where(t => t.UserId == existingToken.UserId && t.RevokedUtc == null))
            {
                t.RevokedUtc = DateTime.UtcNow;
            }
            return Result<AuthResponseDto>.Fail("TOKEN_COMPROMISED", "Session compromised. Please log in again.", 401);
        }

        if (DateTime.UtcNow >= existingToken.ExpiresUtc)
        {
            _logger.LogWarning("Refresh failed: token expired for user {UserId}", existingToken.UserId);
            return Result<AuthResponseDto>.Fail("TOKEN_EXPIRED", "Refresh token has expired.", 401);
        }

        var user = GetUserById(existingToken.UserId);
        if (user is null)
        {
            return Result<AuthResponseDto>.Fail("USER_NOT_FOUND", "User not found.", 401);
        }

        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id);

        existingToken.RevokedUtc = DateTime.UtcNow;
        existingToken.ReplacedBy = newRefreshToken.Token;

        _refreshTokens.Add(newRefreshToken);

        _logger.LogInformation("Refreshed token for user {UserId} with rotation", user.Id);

        var response = new AuthResponseDto(
            newAccessToken,
            newRefreshToken.Token,
            "Bearer",
            900,
            user.ToDto()
        );

        return Result<AuthResponseDto>.Ok(response);
    }

    public Result<bool> Logout(string refreshTokenStr)
    {
        var existingToken = _refreshTokens.FirstOrDefault(t => t.Token == refreshTokenStr);
        if (existingToken != null && existingToken.RevokedUtc is null)
        {
            existingToken.RevokedUtc = DateTime.UtcNow;
            _logger.LogInformation("Logged out refresh token for user {UserId}", existingToken.UserId);
        }

        return Result<bool>.Ok(true);
    }
}
