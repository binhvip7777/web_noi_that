using System.Data;
using Sland.WinForms.Helpers;
using Sland.WinForms.Models;

namespace Sland.WinForms.DataAccess
{
    public class DashboardRepository
    {
        public DashboardSummary GetSummary()
        {
            return new DashboardSummary
            {
                OrdersCount = DbHelper.ToInt(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM orders")),
                ProductsCount = DbHelper.ToInt(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM products")),
                UsersCount = DbHelper.ToInt(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM users WHERE role = 'user'")),
                RevenueTotal = DbHelper.ToDecimal(DbHelper.ExecuteScalar(
                    "SELECT ISNULL(SUM(total_money), 0) FROM orders WHERE status <> @cancelledStatus",
                    new System.Data.SqlClient.SqlParameter("@cancelledStatus", OrderStatuses.Cancelled))),
                PendingOrders = DbHelper.ToInt(DbHelper.ExecuteScalar(
                    "SELECT COUNT(1) FROM orders WHERE status = @pendingStatus",
                    new System.Data.SqlClient.SqlParameter("@pendingStatus", OrderStatuses.Pending))),
                LowStockProducts = DbHelper.ToInt(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM products WHERE quantity <= 5")),
                NewContacts = DbHelper.ToInt(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM contacts WHERE status = 'new'"))
            };
        }

        public DataTable GetRevenueReport(System.DateTime fromDate, System.DateTime toDate)
        {
            return DbHelper.GetDataTable(@"
SELECT CAST(created_at AS date) AS report_date,
       COUNT(1) AS total_orders,
       SUM(total_money) AS revenue
FROM orders
WHERE created_at >= @fromDate
  AND created_at < DATEADD(day, 1, @toDate)
  AND status <> @cancelledStatus
GROUP BY CAST(created_at AS date)
ORDER BY report_date",
                new System.Data.SqlClient.SqlParameter("@fromDate", fromDate.Date),
                new System.Data.SqlClient.SqlParameter("@toDate", toDate.Date),
                new System.Data.SqlClient.SqlParameter("@cancelledStatus", OrderStatuses.Cancelled));
        }

        public DataTable GetProductSalesReport(System.DateTime fromDate, System.DateTime toDate)
        {
            return DbHelper.GetDataTable(@"
SELECT TOP 10
       od.product_id,
       od.product_name,
       SUM(od.quantity) AS total_quantity,
       SUM(od.price * od.quantity) AS total_revenue,
       COUNT(DISTINCT od.order_id) AS total_orders
FROM order_details od
INNER JOIN orders o ON od.order_id = o.id
WHERE o.created_at >= @fromDate
  AND o.created_at < DATEADD(day, 1, @toDate)
  AND o.status <> @cancelledStatus
GROUP BY od.product_id, od.product_name
ORDER BY total_revenue DESC, total_quantity DESC, od.product_name ASC",
                new System.Data.SqlClient.SqlParameter("@fromDate", fromDate.Date),
                new System.Data.SqlClient.SqlParameter("@toDate", toDate.Date),
                new System.Data.SqlClient.SqlParameter("@cancelledStatus", OrderStatuses.Cancelled));
        }
    }
}
