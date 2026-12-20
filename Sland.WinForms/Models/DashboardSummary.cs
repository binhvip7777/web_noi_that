namespace Sland.WinForms.Models
{
    public class DashboardSummary
    {
        public int OrdersCount { get; set; }
        public int ProductsCount { get; set; }
        public int UsersCount { get; set; }
        public decimal RevenueTotal { get; set; }
        public int PendingOrders { get; set; }
        public int LowStockProducts { get; set; }
        public int NewContacts { get; set; }
    }
}
