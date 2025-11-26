using Microsoft.AspNetCore.Mvc;
using InvoiceManagement.BusinessLogic.Services;
using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Models;
using Microsoft.EntityFrameworkCore;
using AspNetCoreGeneratedDocument;

namespace InvoiceManagement.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;
        private readonly IInvoiceService _invoiceService; 

        // Constructor الصحيح بعد التعديل
        public HomeController(
            ICustomerService customerService, 
            IProductService productService,
            IInvoiceService invoiceService
        )
        {
            _customerService = customerService;
            _productService = productService;
            _invoiceService = invoiceService;  // تخزين خدمة الفواتير
        }

        public async Task<IActionResult> Home()
        {
            return View("Presentation/Views/Customer/Home.cshtml");
        }

        // عرض جميع العملاء
        public async Task<IActionResult> Customers()
        {
            var customers = await _customerService.GetAllCustomer();

            var customerVMs = new CustomerViewModel
            {
                CustomerV = customers.Select(c => new Customer
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name,
                    Address = c.Address,
                    Email = c.Email,
                    Phone = c.Phone
                }).ToList()
            };

            return View("~/Presentation/Views/Customer/Customers.cshtml", customerVMs);
        }

        // Show all users
        public async Task<IActionResult> Users()
        {
            var users = await _customerService.GetAllCustomer();

            var userVMs = new CustomerViewModel
            {
                UserV = users.Select(u => new User
                {
                    UserId = u.CustomerId,
                    Username = u.Name,
                    PasswordHash = "hashed_password",
                    Role = "User",
                    Email = u.Email,
                    CreatedAt = DateTime.Now
                }).ToList()
            };

            return View("~/Presentation/Views/Customer/Users.cshtml", userVMs);
        }

        // عرض جميع المنتجات
        public async Task<IActionResult> Products()
        {
            var products = await _productService.GetAllProducts();

            var productVMs = new CustomerViewModel
            {
                ProductV = products.Select(p => new Product
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    Description = p.Description
                }).ToList()
            };

            return View("~/Presentation/Views/Customer/Products.cshtml", productVMs);
        }

        // عرض جميع الفواتير
        public async Task<IActionResult> Invoices()
        {
            var invoices = await _invoiceService.GetAllInvoices();

            var invoiceVMs = new InvoiceViewModel
            {
                InvoiceV = invoices.Select(i => new Invoice
                {
                    InvoiceId = i.InvoiceId,
                    CustomerId = i.CustomerId,
                    InvoiceNumber = i.InvoiceNumber,
                    InvoiceDate = i.InvoiceDate,
                    DueDate = i.DueDate,
                    TotalAmount = i.TotalAmount ?? 0.0m,
                    TaxAmount = i.TaxAmount ?? 0.0m,
                    DiscountAmount = i.DiscountAmount ?? 0.0m,
                    Status = i.Status
                }).ToList()
            };

            return View("~/Presentation/Views/Customer/Invoices.cshtml", invoiceVMs);
        }

        // صفحة المدفوعات (Placeholder)
        public async Task<IActionResult> Payments()
        {
            var payments = await _customerService.GetAllCustomer();

            var paymentVMs = new CustomerViewModel
            {
                PaymentV = payments.Select(p => new Payment
                {
                    PaymentId = p.CustomerId,
                    InvoiceId = 0,
                    PaymentDate = DateTime.Now
                }).ToList()
            };

            return View("~/Presentation/Views/Customer/Payments.cshtml", paymentVMs);
        }

        // صفحة عناصر الفاتورة (Placeholder)
        public async Task<IActionResult> InvoiceItems()
        {
            var invoiceItems = await _customerService.GetAllCustomer();

            var invoiceItemVMs = new CustomerViewModel
            {
                InvoiceItemV = invoiceItems.Select(ii => new InvoiceItem
                {
                    InvoiceItemId = ii.CustomerId,
                    InvoiceId = 0,
                    ProductId = 0,
                    Quantity = 1,
                    UnitPrice = 0.0m
                }).ToList()
            };

            return View("~/Presentation/Views/Customer/InvoiceItems.cshtml", invoiceItemVMs); 
        }
    }
}
