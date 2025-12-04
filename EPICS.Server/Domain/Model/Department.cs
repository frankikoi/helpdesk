namespace EPICS.Server.Domain.Model
{
    public class Department
    {
        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string? Remarks { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime RowVersion { get; set; }

        public string? LastModifiedBy { get; set; }
    }
}
