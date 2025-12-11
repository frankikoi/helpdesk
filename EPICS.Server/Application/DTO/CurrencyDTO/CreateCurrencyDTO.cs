namespace EPICS.Server.Application.DTO.CurrencyDTO
{
    public class CreateCurrencyDTO
    {
        public int CurrencyId { get; set; }

        public string? CCYCode { get; set; }

        public string? CCYDescription { get; set; }

        public int DecimalPlaces { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; } = "System";

        public DateTime RowVersion { get; set; }

        public string? LastModifiedBy { get; set; } = "System";
    }
}
