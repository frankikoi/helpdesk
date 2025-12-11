namespace EPICS.Server.Application.DTO.GeneralSettingDTO
{
    public class UpdateGeneralSettingDTO
    {
        public int Id { get; set; }

        public int LockOutLimit { get; set; }

        public int PasswordDuration { get; set; }

        public int ItemsPerPageView { get; set; }

        public int PasswordMinLength { get; set; }

        public int PasswordMaxLength { get; set; }

        public string? PassKeyReset { get; set; }

        public string? LastModifiedBy { get; set; } 
    }
}
