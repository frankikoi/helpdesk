namespace EPICS.Server.Domain.Model
{
    public class Currency
    {
        public int CurrencyId { get; set; }

        public string? CCYCode { get; set; }

        public string? CCYDescription { get; set; }

        public int DecimalPlaces { get; set; }
    }
}
