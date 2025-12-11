namespace EPICS.Server.Domain.Model
{
    public class UserAccessible
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public int DepartmentId { get; set; }

        public bool HasAccess { get; set; }
    }
}
