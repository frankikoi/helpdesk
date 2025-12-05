namespace EPICS.Server.Application.DTO.DepartmentDTO
{
    public class CreateDepartmentDTO
    {
        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string? Remarks { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; } = "System";

        public DateTime RowVersion { get; set; }

        public string? LastModifiedBy { get; set; } = "System";
    }
}
