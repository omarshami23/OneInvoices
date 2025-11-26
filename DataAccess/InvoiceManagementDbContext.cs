using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManagement.DataAccess
{
    public class InvoiceManagementDbContext : DbContext
    {
        public InvoiceManagementDbContext(DbContextOptions<InvoiceManagementDbContext> options)
            : base(options)
        { }

       // public DbSet<Customer> Customers { get; set; }

        public DbSet<CustomerEntity> Customers { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        // Add other DbSets as needed
    }
}
