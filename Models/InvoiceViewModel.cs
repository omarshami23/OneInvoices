namespace InvoiceManagement.Models
{
    public class InvoiceViewModel
    {
        public List<Invoice> InvoiceV { get; set; }  // قائمة الفواتير التي سيتم عرضها في الـ View

        public List<Customer> CustomerV { get; set; }  // قائمة العملاء التي سيتم عرضها في الـ View
        public List<User> UserV { get; set; }  // قائمة المستخدمين التي سيتم عرضها في الـ View
    }
}   