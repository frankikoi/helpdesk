namespace EPICS.Server.Domain.Model
{
    public class CBDGroup
    {
        public long CBDGroupId { get; set; }

        public string? CBDGroupName { get; set; }

        public string? Remarks { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime RowVersion { get; set; }

        public string? LastModifiedBy { get; set; }
    }
}
