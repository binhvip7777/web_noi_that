namespace Sland.WinForms.Models
{
    public class VoucherApplyResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Code { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalTotal { get; set; }
    }
}
