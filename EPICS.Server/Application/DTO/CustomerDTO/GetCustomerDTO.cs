namespace EPICS.Server.Application.DTO.CustomerDTO
{
    public class GetCustomerDTO
    {
        public long CustomerId { get; set; }

        public string? CIFCode { get; set; }

        public string? CustomerName { get; set; }

        public string? MailingAddress { get; set; }

        public string? LegalAddress { get; set; }
    }
}
