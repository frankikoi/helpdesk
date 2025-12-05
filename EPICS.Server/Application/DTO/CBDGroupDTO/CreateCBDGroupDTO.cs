namespace EPICS.Server.Application.DTO.CBDGroupDTO
{
    public class CreateCBDGroupDTO
    {
        public long CBDGroupId { get; set; }

        public string? CBDGroupName { get; set; }

        public string? Remarks { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; } 

        public string? CreatedBy { get; set; } = "System";

        public DateTime RowVersion { get; set; } 

        public string? LastModifiedBy { get; set; } =  "System";
    }
}
