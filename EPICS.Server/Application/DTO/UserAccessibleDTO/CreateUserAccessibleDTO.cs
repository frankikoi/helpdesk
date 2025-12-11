namespace EPICS.Server.Application.DTO.UserAccessibleDepartmentDTO
{
    public class CreateUserAccessibleDTO
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        public int DepartmentId { get; set; }

        public bool HasAccess { get; set; }
    }
}
