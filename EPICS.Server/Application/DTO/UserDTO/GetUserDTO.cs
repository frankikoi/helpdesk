using EPICS.Server.Application.DTO.UserAccessibleDepartmentDTO;

namespace EPICS.Server.Application.DTO.UserDTO
{
    public class GetUserDTO
    {
        public string? Id { get; set; }           
        public string? Email { get; set; }       
        public string? UserName { get; set; }    
        public string? UserId{ get; set; }     
        public int DepartmentId { get; set; }   
        public string? DepartmentName { get; set; }    
        public bool Status { get; set; }

        List<GetUserAccessibleDTO>? UserAccessibles { get; set; }
    }
}
