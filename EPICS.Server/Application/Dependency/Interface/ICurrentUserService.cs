namespace EPICS.Server.Application.Dependency.Interface
{
    public interface ICurrentUserService
    {
        string GetUserName();

        string GetEmail();
    }
}
