namespace EPICS.Server.Domain.Model
{
    public class RefreshToken
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public string? TokenHash { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }
    }
}
