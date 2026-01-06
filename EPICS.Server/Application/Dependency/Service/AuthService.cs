using Azure.Core;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EPICS.Server.Application.Dependency.Service
{
    public class AuthService : BaseRepository<User>, IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<AuthService> _logger;
        private readonly IJwtService _jwtService;
        public AuthService(EPicsDbContext context, 
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ILogger<AuthService> logger,
            IJwtService jwtService) : base(context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _jwtService = jwtService;
        }

        public async Task<ResultResponse<string>> LoginAsync(string email, string password)
        {
            string errorMessage;
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    _logger.LogError("Login failed: user {Email} not found", email);
                    errorMessage = "Oops! That email or password doesn’t match. Please try again.";
                    return ResponseHelper.BuildFailure<string>(errorMessage);
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);
                if (!result.Succeeded)
                {
                    _logger.LogInformation("Login failed: invalid password for {Email}", email);
                    errorMessage = "Oops! That email or password doesn’t match. Please try again.";
                    return ResponseHelper.BuildFailure<string>(errorMessage);
                }

                var roles = await _userManager.GetRolesAsync(user);
                var token = _jwtService.GenerateToken(user, roles);

                _logger.LogInformation("Login succeeded for {Email}", email);
                return ResponseHelper.BuildSuccess($"Login success", token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login for {Email}", email);
                errorMessage = "Unexpected error during login";
                return ResponseHelper.BuildFailure<string>(errorMessage);
            }
        }
        public async Task<ResultResponse<AuthResponse>> LoginAsynced(string email, string password)
        {
            var authResponse = new AuthResponse();
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return new() { Success = false, Message = "Login failed. Please check your credentials." };

            var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);
            if (!result.Succeeded)
                return new() { Success = false, Message = "Login failed. Please check your credentials." };

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = _jwtService.GenerateToken(user, roles);

            // Generate new refresh token
            var refreshTokenPlain = _jwtService.GenerateRefreshToken();
            var refreshTokenHash = _jwtService.HashToken(refreshTokenPlain);

            var existing = await _context.tbl_RefreshTokens
       .FirstOrDefaultAsync(x => x.UserId == user.Id);

            if (existing != null)
            {
                existing.TokenHash = refreshTokenHash;
                existing.ExpiresAt = DateTime.UtcNow.AddDays(5); // reset expiry
                //existing.ExpiresAt = DateTime.UtcNow.AddMinutes(5); // Test
                existing.RevokedAt = null; // keep it active
                _logger.LogInformation("Refresh token updated for User {UserId} at {Time}", user.Id, DateTime.UtcNow);
            }
            else
            {
                var rt = new RefreshToken
                {
                    UserId = user.Id,
                    TokenHash = refreshTokenHash,
                    ExpiresAt = DateTime.UtcNow.AddDays(5),
                    //ExpiresAt = DateTime.UtcNow.AddMinutes(5), // Test
                    RevokedAt = null
                };
                _context.tbl_RefreshTokens.Add(rt);
                _logger.LogInformation("Refresh token created for User {UserId} at {Time}", user.Id, DateTime.UtcNow);
            }

            await _context.SaveChangesAsync();


            authResponse = new AuthResponse()
            {
                Token = accessToken,
                RefreshToken = refreshTokenPlain
            };

            return ResponseHelper.BuildSuccess("Login successful", authResponse);
        }

        public Task<string?> GenerateTokenByEmail(string email, string audience)
        {
            throw new NotImplementedException();
        }

   
    }
}
