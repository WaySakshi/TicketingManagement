namespace TicketingData.EntityModel.Company
{
    public class Company
    {
        // NOT NULL (PRIMARY KEY)
        public int Id { get; set; }

        // NOT NULL
        public string CompanyCode { get; set; } = null!;
        public string CompanyName { get; set; } = null!;

        // NULLABLE
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }

        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Pincode { get; set; }

        public string? GSTNumber { get; set; }
        public string? PANNumber { get; set; }

        public string? LogoPath { get; set; }

        // NOT NULL DEFAULT 1
        public bool IsActive { get; set; }

        // NULLABLE
        public int? CreatedBy { get; set; }

        // NOT NULL DEFAULT GETDATE()
        public DateTime CreatedOn { get; set; }

        // NULLABLE
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }

        // NULLABLE (Soft Delete)
        public DateTime? IsDeleted { get; set; }
    }
}
