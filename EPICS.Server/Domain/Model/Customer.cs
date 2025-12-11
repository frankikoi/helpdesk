namespace EPICS.Server.Domain.Model
{
    public class Customer
    {
        public long CustomerId { get; set; }

        public string? CIFCode { get; set; }

        public string? CustomerName { get; set; }

        public string? MailingAddress { get; set; }

        public string? LegalAddress { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime RowVersion { get; set; }

        public string? LastModifiedBy { get; set; }
    }
}
