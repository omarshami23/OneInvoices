namespace InvoiceManagement.Models
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }  // معرف المنتج

        public string? Name { get; set; }  // اسم المنتج

        public decimal Price { get; set; }  // سعر المنتج

        public string? Description { get; set; }  // وصف المنتج

        public DateTime CreatedAt { get; set; }  // تاريخ إنشاء المنتج
    }
}
