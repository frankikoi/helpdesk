namespace EPICS.Server.Domain.Enums
{
    public enum Roles
    {
        OriginatorMaker,
        OriginatorApprover,
        RespondendMaker,
        RespondentApprover,
        Management,
        Viewer,
        Administrator,
    }

    public static class RoleConstants
    {
        public static readonly string[] All = Enum.GetNames(typeof(Roles));
    }
}
