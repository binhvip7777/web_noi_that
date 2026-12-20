namespace Sland.WinForms.Helpers
{
    public static class OrderStatuses
    {
        public const string Pending = "Chờ xử lý";
        public const string Cancelled = "Đã hủy";
        public const string Shipping = "Đang giao";
        public const string Completed = "Hoàn thành";

        public static readonly string[] All = { Pending, Cancelled, Shipping, Completed };
    }
}
