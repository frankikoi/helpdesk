using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface IJwtService
    {
        string GenerateToken(User user, IList<string> roles);

        string GenerateRefreshToken();
        Task<ResultResponse<AuthResponse>> RefreshToken(RefreshRequest request);

        string HashToken(string token);
        Task<string> GenerateSelectedAppToken(User user, IList<string> roles, string audience);
    }
}
