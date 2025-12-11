namespace EPICS.Server.Application.DTO.CurrencyDTO
{
    public class UpdateCurrencyDTO
    {
        public int CurrencyId { get; set; }

        public string? CCYCode { get; set; }

        public string? CCYDescription { get; set; }

        public int DecimalPlaces { get; set; }

        public bool IsDeleted { get; set; }

        public string? LastModifiedBy { get; set; }

    }
}
