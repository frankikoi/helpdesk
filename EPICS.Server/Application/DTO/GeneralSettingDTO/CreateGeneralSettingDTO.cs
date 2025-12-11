namespace EPICS.Server.Application.DTO.GeneralSettingDTO
{
    public class CreateGeneralSettingDTO
    {
        public int Id { get; set; }

        public int LockOutLimit { get; set; }

        public int PasswordDuration { get; set; }

        public int ItemsPerPageView { get; set; }

        public int PasswordMinLength { get; set; }

        public int PasswordMaxLength { get; set; }

        public string? PassKeyReset { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; } = "System";

        public DateTime RowVersion { get; set; }

        public string? LastModifiedBy { get; set; } = "System";
    }
}
