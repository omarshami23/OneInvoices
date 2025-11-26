namespace InvoiceManagement.Models
{
    public class CustomerViewModel
    {
        public List<Customer> CustomerV { get; set; }
        public List<Invoice> InvoiceV { get; set; }
        public List<InvoiceItem> InvoiceItemV { get; set; }
        public List<Payment> PaymentV { get; set; }
        public List<Product> ProductV { get; set; }
        public List<User> UserV { get; set; }

        public int CustomerId { get; set; }

        public string? Name { get; set; }

        public string? Address { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
