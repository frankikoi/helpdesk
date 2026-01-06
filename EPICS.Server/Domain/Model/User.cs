using Microsoft.AspNetCore.Identity;

namespace EPICS.Server.Domain.Model
{
    public class User : IdentityUser
    {
        public string? UserId { get; set; }
        public int DepartmentId { get; set; }
        public bool Status { get; set; }
    }
}
