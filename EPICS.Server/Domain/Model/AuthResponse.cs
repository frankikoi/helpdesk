namespace EPICS.Server.Domain.Model
{
    public class AuthResponse
    {
        public string? Token { get; set; }

        public string? RefreshToken { get; set; }
    }
}
