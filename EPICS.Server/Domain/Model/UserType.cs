namespace EPICS.Server.Domain.Model
{
    public class UserType
    {
        public int Id { get; set; }

        public string? UserTypeRole { get; set; }

        public string? Description { get; set; }

        public bool Status { get; set; }
    }
}
