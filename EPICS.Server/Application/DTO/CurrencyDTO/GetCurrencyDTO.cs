namespace EPICS.Server.Application.DTO.CurrencyDTO
{
    public class GetCurrencyDTO
    {
        public int CurrencyId { get; set; }

        public string? CCYCode { get; set; }

        public string? CCYDescription { get; set; }

        public int DecimalPlaces { get; set; }
    }
}
