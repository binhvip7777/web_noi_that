namespace Sland.WinForms.Models
{
    public class OrderCreateRequest
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string PaymentMethod { get; set; }
        public string VoucherCode { get; set; }
        public decimal DiscountAmount { get; set; }
    }
}
