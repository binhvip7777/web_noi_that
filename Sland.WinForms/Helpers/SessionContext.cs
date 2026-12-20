using System;
using System.Data;
using Sland.WinForms.Models;

namespace Sland.WinForms.Helpers
{
    public sealed class SessionContext
    {
        private static readonly Lazy<SessionContext> _instance = new Lazy<SessionContext>(() => new SessionContext());

        private SessionContext()
        {
            CartTable = CreateCartTable();
        }

        public static SessionContext Current
        {
            get { return _instance.Value; }
        }

        public UserSession User { get; private set; }

        public DataTable CartTable { get; private set; }

        public bool IsLoggedIn
        {
            get { return User != null; }
        }

        public bool IsAdmin
        {
            get { return User != null && string.Equals(User.Role, "admin", StringComparison.OrdinalIgnoreCase); }
        }

        public void SetUser(UserSession user)
        {
            User = user;
        }

        public void Logout()
        {
            User = null;
            CartTable = CreateCartTable();
        }

        public void AddToCart(ProductModel product, int quantity)
        {
            if (quantity <= 0)
            {
                quantity = 1;
            }

            var existingRows = CartTable.Select("ProductId = " + product.Id);
            if (existingRows.Length > 0)
            {
                var row = existingRows[0];
                row["ImageUrl"] = product.ImageUrl ?? string.Empty;
                row["Quantity"] = Convert.ToInt32(row["Quantity"]) + quantity;
                row["LineTotal"] = Convert.ToDecimal(row["Price"]) * Convert.ToInt32(row["Quantity"]);
            }
            else
            {
                var row = CartTable.NewRow();
                row["ProductId"] = product.Id;
                row["ProductName"] = product.Name;
                row["ImageUrl"] = product.ImageUrl ?? string.Empty;
                row["Price"] = product.Price;
                row["Quantity"] = quantity;
                row["LineTotal"] = product.Price * quantity;
                CartTable.Rows.Add(row);
            }
        }

        public void RemoveFromCart(int productId)
        {
            var rows = CartTable.Select("ProductId = " + productId);
            foreach (var row in rows)
            {
                CartTable.Rows.Remove(row);
            }
        }

        public void ClearCart()
        {
            CartTable.Rows.Clear();
        }

        public decimal GetCartSubtotal()
        {
            decimal total = 0;
            foreach (DataRow row in CartTable.Rows)
            {
                total += Convert.ToDecimal(row["LineTotal"]);
            }

            return total;
        }

        private static DataTable CreateCartTable()
        {
            var table = new DataTable();
            table.Columns.Add("ProductId", typeof(int));
            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("ImageUrl", typeof(string));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("LineTotal", typeof(decimal), "Price * Quantity");
            return table;
        }
    }
}
