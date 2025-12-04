namespace EPICS.Server.Application.Helpers.Common
{
    public class ResultResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Item { get; set; }
    }
}
