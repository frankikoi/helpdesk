using EPICS.Server.Application.Helpers.Common;
using EPICS.Server.Application.Repository.BaseRepository;
using EPICS.Server.Domain.Model;

namespace EPICS.Server.Application.Dependency.Interface
{
    public interface IAuthService : IBaseRepository<User>
    {
        Task<ResultResponse<string>> LoginAsync(string email, string password);

        Task<ResultResponse<AuthResponse>> LoginAsynced(string email, string password);




        Task<string?> GenerateTokenByEmail(string email, string audience);
    }
}
