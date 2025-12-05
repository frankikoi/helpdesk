namespace EPICS.Server.Application.DTO.CBDGroupDTO
{
    public class UpdateCBDGroupDTO
    {
        public long CBDGroupId { get; set; }

        public string? CBDGroupName { get; set; }

        public string? Remarks { get; set; }

        public bool IsDeleted { get; set; }

        public string? LastModifiedBy { get; set; } 
    }
}
