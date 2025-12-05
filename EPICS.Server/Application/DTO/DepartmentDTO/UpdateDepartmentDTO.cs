namespace EPICS.Server.Application.DTO.DepartmentDTO
{
    public class UpdateDepartmentDTO
    {
        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string? Remarks { get; set; }

        public bool IsDeleted { get; set; }

        public string? LastModifiedBy { get; set; }
    }
}
