using Azure.Core;
using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Helpers.Utilities;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Data;
using EPICS.Server.Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EPICS.Server.Application.Dependency.Service
{
    public class JwtService :BaseRepository<RefreshToken>, IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        public JwtService(EPicsDbContext context, IConfiguration configuration, UserManager<User> userManager) : base(context)
        {
            _configuration = configuration;
            _userManager = userManager;
        }

        public string GenerateToken(User user, IList<string> roles)
        {
            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim("Name", user.UserName ?? ""),
            new Claim("Email", user.Email ?? ""),
            //new Claim("firstName", user.FirstName ?? ""),
            //new Claim("lastName", user.LastName ?? ""),
            //new Claim("department", user.Department ?? ""),
            //new Claim("lanId", user.LanId ?? "")
        };

            // Add role claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var expiryMinutes = int.Parse(_configuration["Jwt:ExpiryMinutes"]);

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: "https://localhost:44395/",
                claims: claims,
                //expires: DateTime.UtcNow.AddSeconds(60),
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            // cryptographically strong random token
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        public async Task<ResultResponse<AuthResponse>> RefreshToken(RefreshRequest request)
        {
            var authResponse = new AuthResponse();
            // 1) Validate refresh token presence
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return ResponseHelper.BuildFailure<AuthResponse>("Invalid refresh token");

            var refreshHash = HashToken(request.RefreshToken);
            var stored = await _context.tbl_RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == refreshHash);

            // 2) Validate refresh token status
            if (stored == null || stored.RevokedAt != null || stored.ExpiresAt < DateTime.UtcNow)
            return ResponseHelper.BuildFailure<AuthResponse>("Refresh token expired or invalid");


            var user = await _userManager.FindByIdAsync(stored.UserId);
            if (user == null)
            return ResponseHelper.BuildFailure<AuthResponse>("User not found");

            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = GenerateToken(user, roles);

            // Optional: rotate refresh tokens
            var newRefreshPlain = GenerateRefreshToken();
            stored.TokenHash = HashToken(newRefreshPlain);
            //stored.ExpiresAt = DateTime.UtcNow.AddDays(7);
            stored.RevokedAt = null;
            
            authResponse = new AuthResponse()
            {
                Token = newAccessToken,
                RefreshToken = newRefreshPlain
            };
            await _context.SaveChangesAsync();

            return ResponseHelper.BuildSuccess("Generate refresh token success", authResponse);
        }
        
        public string HashToken(string token) =>
            Convert.ToBase64String(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token)));

        public async Task<string> GenerateSelectedAppToken(User user, IList<string> roles, string audience)
        {
            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id),
        //new Claim("email", user.Email ?? ""),
        //new Claim("firstName", user.FirstName ?? ""),
        //new Claim("lastName", user.LastName ?? ""),
        //new Claim("department", user.Department ?? ""),
        //new Claim("lanId", user.LanId ?? "")
    };

            // Add role claims
            foreach (var role in roles)
            {
                claims.Add(new Claim("role", role));
            }

            var expiryMinutes = int.Parse(_configuration["Jwt:ExpiryMinutes"]);
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
