

using InvoiceManagement.Models;

namespace InvoiceManagement.Domain.Entities
{
    public class CustomerEntity
    {
        public int CustomerId { get; set; }

        public string? Name { get; set; }

        public string? Address { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    }
}
