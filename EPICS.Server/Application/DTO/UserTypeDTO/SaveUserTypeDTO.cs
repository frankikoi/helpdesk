namespace EPICS.Server.Application.DTO.UserTypeDTO
{
    public class SaveUserTypeDTO
    {
        public int Id { get; set; }

        public string? UserTypeRole { get; set; }

        public string? Description { get; set; }

        public bool Status { get; set; } = true;
    }
}
