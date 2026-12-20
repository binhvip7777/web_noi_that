using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;
using Sland.WinForms.Models;

namespace Sland.WinForms.DataAccess
{
    public class OrderRepository
    {
        private readonly VoucherRepository _voucherRepository = new VoucherRepository();

        public DataTable GetOrders(int userId, bool isAdmin, string status)
        {
            var sql = @"
SELECT o.id, o.user_id, u.username, o.fullname, o.phone, o.address, o.payment_method,
       o.payment_status, o.paid_at, o.payment_note,
       o.payment_proof_image, o.voucher_code, o.discount_amount, o.total_money, o.status, o.momo_order_id,
       o.created_at, o.estimated_delivery, o.delivery_note, o.ref_code
FROM orders o
LEFT JOIN users u ON o.user_id = u.id
WHERE 1 = 1";

            using (var connection = DbHelper.CreateConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                if (!isAdmin)
                {
                    sql += " AND o.user_id = @userId";
                    command.Parameters.AddWithValue("@userId", userId);
                }

                if (!string.IsNullOrWhiteSpace(status) && status != FilterValues.All)
                {
                    sql += " AND o.status = @status";
                    command.Parameters.AddWithValue("@status", status);
                }

                sql += " ORDER BY o.id DESC";
                command.CommandText = sql;

                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public DataTable GetOrderDetails(int orderId)
        {
            return DbHelper.GetDataTable(@"
SELECT od.id, od.order_id, od.product_id, od.product_name, od.price, od.quantity,
       od.price * od.quantity AS line_total
FROM order_details od
WHERE od.order_id = @orderId", new SqlParameter("@orderId", orderId));
        }

        public DataTable GetOrderStatusHistory(int orderId, int userId, bool isAdmin)
        {
            const string sql = @"
SELECT h.id, h.order_id, h.status, h.note, h.created_at
FROM order_status_history h
INNER JOIN orders o ON h.order_id = o.id
WHERE h.order_id = @orderId
  AND (@isAdmin = 1 OR o.user_id = @userId)
ORDER BY h.created_at DESC, h.id DESC";

            return DbHelper.GetDataTable(sql,
                new SqlParameter("@orderId", orderId),
                new SqlParameter("@userId", userId),
                new SqlParameter("@isAdmin", isAdmin ? 1 : 0));
        }

        public int CreateOrder(OrderCreateRequest request, DataTable cartTable, UserSession session)
        {
            if (cartTable.Rows.Count == 0)
            {
                throw new ApplicationException("Giỏ hàng trống.");
            }

            using (var connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        decimal subtotal = 0;
                        foreach (DataRow cartRow in cartTable.Rows)
                        {
                            var productId = Convert.ToInt32(cartRow["ProductId"]);
                            var quantity = Convert.ToInt32(cartRow["Quantity"]);

                            using (var stockCommand = new SqlCommand("SELECT name, quantity, price FROM products WHERE id = @id", connection, transaction))
                            {
                                stockCommand.Parameters.AddWithValue("@id", productId);
                                using (var reader = stockCommand.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        throw new ApplicationException("Sản phẩm không tồn tại.");
                                    }

                                    var stock = Convert.ToInt32(reader["quantity"]);
                                    if (quantity > stock)
                                    {
                                        var name = Convert.ToString(reader["name"]);
                                        throw new ApplicationException("Sản phẩm " + name + " chỉ còn " + stock + ".");
                                    }
                                }
                            }

                            subtotal += Convert.ToDecimal(cartRow["LineTotal"]);
                        }

                        decimal voucherDiscount = 0;
                        if (!string.IsNullOrWhiteSpace(request.VoucherCode))
                        {
                            var voucher = _voucherRepository.ApplyVoucher(request.VoucherCode, subtotal);
                            if (!voucher.Success)
                            {
                                throw new ApplicationException(voucher.Message);
                            }
                            voucherDiscount = voucher.Discount;
                        }

                        var discountBase = subtotal - voucherDiscount;
                        if (discountBase < 0) discountBase = 0;
                        var paymentDiscount = IsPaymentDiscountMethod(request.PaymentMethod)
                            ? Math.Round(discountBase * 5M / 100M, 0)
                            : 0;
                        var discount = voucherDiscount + paymentDiscount;
                        var total = subtotal - discount;
                        if (total < 0) total = 0;
                        var estimatedDelivery = request.PaymentMethod == "cod" ? DateTime.Today.AddDays(3) : DateTime.Today.AddDays(2);
                        int orderId;

                        using (var orderCommand = new SqlCommand(@"
INSERT INTO orders(user_id, fullname, phone, address, payment_method, payment_status, payment_note, voucher_code, discount_amount, total_money, status, created_at, estimated_delivery)
OUTPUT INSERTED.id
VALUES(@userId, @fullname, @phone, @address, @paymentMethod, @paymentStatus, NULL, NULLIF(@voucherCode, ''), @discountAmount, @totalMoney, @orderStatus, GETDATE(), @estimatedDelivery)", connection, transaction))
                        {
                            orderCommand.Parameters.AddWithValue("@userId", session.Id);
                            orderCommand.Parameters.AddWithValue("@fullname", request.FullName);
                            orderCommand.Parameters.AddWithValue("@phone", request.Phone);
                            orderCommand.Parameters.AddWithValue("@address", request.Address);
                            orderCommand.Parameters.AddWithValue("@paymentMethod", request.PaymentMethod);
                            orderCommand.Parameters.AddWithValue("@paymentStatus", PaymentStatuses.Unpaid);
                            orderCommand.Parameters.AddWithValue("@orderStatus", OrderStatuses.Pending);
                            orderCommand.Parameters.AddWithValue("@voucherCode", request.VoucherCode ?? string.Empty);
                            orderCommand.Parameters.AddWithValue("@discountAmount", discount);
                            orderCommand.Parameters.AddWithValue("@totalMoney", total);
                            orderCommand.Parameters.AddWithValue("@estimatedDelivery", estimatedDelivery);
                            orderId = Convert.ToInt32(orderCommand.ExecuteScalar());
                        }

                        foreach (DataRow cartRow in cartTable.Rows)
                        {
                            var productId = Convert.ToInt32(cartRow["ProductId"]);
                            var quantity = Convert.ToInt32(cartRow["Quantity"]);
                            var price = Convert.ToDecimal(cartRow["Price"]);
                            var productName = Convert.ToString(cartRow["ProductName"]);

                            using (var detailCommand = new SqlCommand(@"
INSERT INTO order_details(order_id, product_id, product_name, price, quantity)
VALUES(@orderId, @productId, @productName, @price, @quantity)", connection, transaction))
                            {
                                detailCommand.Parameters.AddWithValue("@orderId", orderId);
                                detailCommand.Parameters.AddWithValue("@productId", productId);
                                detailCommand.Parameters.AddWithValue("@productName", productName);
                                detailCommand.Parameters.AddWithValue("@price", price);
                                detailCommand.Parameters.AddWithValue("@quantity", quantity);
                                detailCommand.ExecuteNonQuery();
                            }

                            using (var updateStockCommand = new SqlCommand("UPDATE products SET quantity = quantity - @quantity WHERE id = @productId", connection, transaction))
                            {
                                updateStockCommand.Parameters.AddWithValue("@productId", productId);
                                updateStockCommand.Parameters.AddWithValue("@quantity", quantity);
                                updateStockCommand.ExecuteNonQuery();
                            }
                        }

                        using (var historyCommand = new SqlCommand(@"
INSERT INTO order_status_history(order_id, status, note, created_at)
VALUES(@orderId, @status, @note, GETDATE())", connection, transaction))
                        {
                            historyCommand.Parameters.AddWithValue("@orderId", orderId);
                            historyCommand.Parameters.AddWithValue("@status", OrderStatuses.Pending);
                            historyCommand.Parameters.AddWithValue("@note", "Đơn hàng đang chờ xử lý.");
                            historyCommand.ExecuteNonQuery();
                        }

                        if (!string.IsNullOrWhiteSpace(request.VoucherCode))
                        {
                            using (var voucherCommand = new SqlCommand("UPDATE vouchers SET used_count = used_count + 1 WHERE UPPER(code) = UPPER(@code)", connection, transaction))
                            {
                                voucherCommand.Parameters.AddWithValue("@code", request.VoucherCode);
                                voucherCommand.ExecuteNonQuery();
                            }
                        }

                        CreateAffiliateCommissionIfNeeded(connection, transaction, session.Id, orderId, total);

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public void RequestPaymentConfirmation(int orderId, int userId, string paymentMethod, string paymentProofImage)
        {
            using (var connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = null;
                        string paymentStatus = null;
                        int orderUserId;

                        using (var checkCommand = new SqlCommand("SELECT user_id, status, payment_status FROM orders WHERE id = @orderId", connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@orderId", orderId);
                            using (var reader = checkCommand.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new ApplicationException("Không tìm thấy đơn hàng.");
                                }

                                orderUserId = Convert.ToInt32(reader["user_id"]);
                                currentStatus = Convert.ToString(reader["status"]);
                                paymentStatus = Convert.ToString(reader["payment_status"]);
                            }
                        }

                        if (orderUserId != userId)
                        {
                            throw new ApplicationException("Bạn không có quyền thao tác với đơn hàng này.");
                        }

                        if (string.Equals(currentStatus, OrderStatuses.Cancelled, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new ApplicationException("Đơn hàng đã bị hủy nên không thể thanh toán.");
                        }

                        if (string.Equals(paymentStatus, PaymentStatuses.Paid, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new ApplicationException("Đơn hàng này đã được xác nhận thanh toán.");
                        }

                        if (string.Equals(paymentStatus, PaymentStatuses.WaitingConfirmation, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new ApplicationException("Đơn hàng đã được gửi yêu cầu xác nhận thanh toán trước đó.");
                        }

                        using (var updateCommand = new SqlCommand(@"
UPDATE orders
SET payment_status = @paymentStatus,
    payment_note = @paymentNote,
    payment_proof_image = @paymentProofImage
WHERE id = @orderId", connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@orderId", orderId);
                            updateCommand.Parameters.AddWithValue("@paymentStatus", PaymentStatuses.WaitingConfirmation);
                            updateCommand.Parameters.AddWithValue("@paymentProofImage", paymentProofImage);
                            updateCommand.Parameters.AddWithValue("@paymentNote", paymentMethod == "momo"
                                ? "Khách hàng đã thanh toán qua MoMo và gửi yêu cầu xác nhận."
                                : "Khách hàng đã chuyển khoản và gửi yêu cầu xác nhận thanh toán.");
                            updateCommand.ExecuteNonQuery();
                        }

                        using (var historyCommand = new SqlCommand(@"
INSERT INTO order_status_history(order_id, status, note, created_at)
VALUES(@orderId, @status, @note, GETDATE())", connection, transaction))
                        {
                            historyCommand.Parameters.AddWithValue("@orderId", orderId);
                            historyCommand.Parameters.AddWithValue("@status", currentStatus ?? OrderStatuses.Pending);
                            historyCommand.Parameters.AddWithValue("@note", paymentMethod == "momo"
                                ? "Khách hàng gửi yêu cầu xác nhận thanh toán qua MoMo."
                                : "Khách hàng gửi yêu cầu xác nhận thanh toán chuyển khoản.");
                            historyCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void ConfirmPayment(int orderId, int adminId)
        {
            using (var connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = null;
                        string paymentStatus = null;

                        using (var checkCommand = new SqlCommand("SELECT status, payment_status FROM orders WHERE id = @orderId", connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@orderId", orderId);
                            using (var reader = checkCommand.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new ApplicationException("Không tìm thấy đơn hàng.");
                                }

                                currentStatus = Convert.ToString(reader["status"]);
                                paymentStatus = Convert.ToString(reader["payment_status"]);
                            }
                        }

                        if (string.Equals(paymentStatus, PaymentStatuses.Paid, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new ApplicationException("Đơn hàng này đã được xác nhận thanh toán trước đó.");
                        }

                        using (var updateCommand = new SqlCommand(@"
UPDATE orders
SET payment_status = @paymentStatus,
    paid_at = GETDATE(),
    payment_note = N'Admin xác nhận đã thanh toán.'
WHERE id = @orderId", connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@orderId", orderId);
                            updateCommand.Parameters.AddWithValue("@paymentStatus", PaymentStatuses.Paid);
                            updateCommand.ExecuteNonQuery();
                        }

                        using (var historyCommand = new SqlCommand(@"
INSERT INTO order_status_history(order_id, status, note, created_at)
VALUES(@orderId, @status, N'Admin xác nhận đơn hàng đã thanh toán.', GETDATE())", connection, transaction))
                        {
                            historyCommand.Parameters.AddWithValue("@orderId", orderId);
                            historyCommand.Parameters.AddWithValue("@status", currentStatus ?? OrderStatuses.Pending);
                            historyCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void AdvanceOrderStatus(int orderId, int adminId)
        {
            using (var connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = null;

                        using (var checkCommand = new SqlCommand("SELECT status FROM orders WHERE id = @orderId", connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@orderId", orderId);
                            using (var reader = checkCommand.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new ApplicationException("Không tìm thấy đơn hàng.");
                                }

                                currentStatus = Convert.ToString(reader["status"]);
                            }
                        }

                        string nextStatus;
                        string note;

                        if (string.Equals(currentStatus, OrderStatuses.Pending, StringComparison.OrdinalIgnoreCase))
                        {
                            nextStatus = OrderStatuses.Shipping;
                            note = "Admin chuyển đơn hàng sang trạng thái đang giao.";
                        }
                        else if (string.Equals(currentStatus, OrderStatuses.Shipping, StringComparison.OrdinalIgnoreCase))
                        {
                            nextStatus = OrderStatuses.Completed;
                            note = "Admin xác nhận đơn hàng đã hoàn thành.";
                        }
                        else if (string.Equals(currentStatus, OrderStatuses.Completed, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new ApplicationException("Đơn hàng này đã hoàn thành.");
                        }
                        else if (string.Equals(currentStatus, OrderStatuses.Cancelled, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new ApplicationException("Đơn hàng đã bị hủy nên không thể xử lý tiếp.");
                        }
                        else
                        {
                            throw new ApplicationException("Không thể chuyển trạng thái từ: " + currentStatus);
                        }

                        using (var updateCommand = new SqlCommand("UPDATE orders SET status = @status WHERE id = @orderId", connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@orderId", orderId);
                            updateCommand.Parameters.AddWithValue("@status", nextStatus);
                            updateCommand.ExecuteNonQuery();
                        }

                        using (var historyCommand = new SqlCommand(@"
INSERT INTO order_status_history(order_id, status, note, created_at)
VALUES(@orderId, @status, @note, GETDATE())", connection, transaction))
                        {
                            historyCommand.Parameters.AddWithValue("@orderId", orderId);
                            historyCommand.Parameters.AddWithValue("@status", nextStatus);
                            historyCommand.Parameters.AddWithValue("@note", note);
                            historyCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void CancelOrder(int orderId, int userId, bool isAdmin)
        {
            using (var connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = null;
                        string voucherCode = null;
                        int orderUserId;

                        using (var checkCommand = new SqlCommand("SELECT user_id, status, voucher_code FROM orders WHERE id = @orderId", connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@orderId", orderId);
                            using (var reader = checkCommand.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new ApplicationException("Không tìm thấy đơn hàng.");
                                }

                                orderUserId = Convert.ToInt32(reader["user_id"]);
                                currentStatus = Convert.ToString(reader["status"]);
                                voucherCode = reader["voucher_code"] == DBNull.Value ? null : Convert.ToString(reader["voucher_code"]);
                            }
                        }

                        if (!isAdmin && orderUserId != userId)
                        {
                            throw new ApplicationException("Bạn không có quyền hủy đơn hàng này.");
                        }

                        if (!string.Equals(currentStatus, OrderStatuses.Pending, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new ApplicationException("Chỉ có thể hủy đơn hàng đang chờ xử lý.");
                        }

                        using (var restoreStockCommand = new SqlCommand(@"
UPDATE p
SET p.quantity = p.quantity + od.quantity
FROM products p
INNER JOIN order_details od ON p.id = od.product_id
WHERE od.order_id = @orderId", connection, transaction))
                        {
                            restoreStockCommand.Parameters.AddWithValue("@orderId", orderId);
                            restoreStockCommand.ExecuteNonQuery();
                        }

                        using (var updateOrderCommand = new SqlCommand(@"
UPDATE orders
SET status = @status,
    delivery_note = @note
WHERE id = @orderId", connection, transaction))
                        {
                            updateOrderCommand.Parameters.AddWithValue("@orderId", orderId);
                            updateOrderCommand.Parameters.AddWithValue("@status", OrderStatuses.Cancelled);
                            updateOrderCommand.Parameters.AddWithValue("@note", isAdmin ? "Admin hủy đơn hàng." : "Khách hàng hủy đơn hàng.");
                            updateOrderCommand.ExecuteNonQuery();
                        }

                        using (var historyCommand = new SqlCommand(@"
INSERT INTO order_status_history(order_id, status, note, created_at)
VALUES(@orderId, @status, @note, GETDATE())", connection, transaction))
                        {
                            historyCommand.Parameters.AddWithValue("@orderId", orderId);
                            historyCommand.Parameters.AddWithValue("@status", OrderStatuses.Cancelled);
                            historyCommand.Parameters.AddWithValue("@note", isAdmin ? "Admin hủy đơn hàng và hoàn lại tồn kho." : "Khách hàng hủy đơn hàng, hệ thống hoàn lại tồn kho.");
                            historyCommand.ExecuteNonQuery();
                        }

                        if (!string.IsNullOrWhiteSpace(voucherCode))
                        {
                            using (var voucherCommand = new SqlCommand(@"
UPDATE vouchers
SET used_count = CASE WHEN used_count > 0 THEN used_count - 1 ELSE 0 END
WHERE UPPER(code) = UPPER(@code)", connection, transaction))
                            {
                                voucherCommand.Parameters.AddWithValue("@code", voucherCode);
                                voucherCommand.ExecuteNonQuery();
                            }
                        }

                        ReverseAffiliateCommission(connection, transaction, orderId);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static bool IsPaymentDiscountMethod(string paymentMethod)
        {
            return string.Equals(paymentMethod, "bank_transfer", StringComparison.OrdinalIgnoreCase)
                || string.Equals(paymentMethod, "momo", StringComparison.OrdinalIgnoreCase);
        }

        private static void CreateAffiliateCommissionIfNeeded(SqlConnection connection, SqlTransaction transaction, int buyerId, int orderId, decimal total)
        {
            string refCode = null;
            using (var userCommand = new SqlCommand("SELECT referred_by FROM users WHERE id = @buyerId", connection, transaction))
            {
                userCommand.Parameters.AddWithValue("@buyerId", buyerId);
                var value = userCommand.ExecuteScalar();
                refCode = value == null || value == DBNull.Value ? null : Convert.ToString(value);
            }

            if (string.IsNullOrWhiteSpace(refCode))
            {
                return;
            }

            using (var affiliateCommand = new SqlCommand("SELECT TOP 1 id, commission_rate FROM affiliates WHERE ref_code = @refCode", connection, transaction))
            {
                affiliateCommand.Parameters.AddWithValue("@refCode", refCode);
                using (var reader = affiliateCommand.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return;
                    }

                    var affiliateId = Convert.ToInt32(reader["id"]);
                    var commissionRate = Convert.ToDecimal(reader["commission_rate"]);
                    var commissionAmount = Math.Round(total * commissionRate / 100M, 0);
                    reader.Close();

                    using (var commissionCommand = new SqlCommand(@"
INSERT INTO affiliate_commissions(affiliate_id, order_id, buyer_id, order_amount, commission_rate, commission_amt, type, status, note, created_at)
VALUES(@affiliateId, @orderId, @buyerId, @orderAmount, @commissionRate, @commissionAmt, 'sale', 'pending', N'Hoa hồng từ đơn hàng desktop.', GETDATE())", connection, transaction))
                    {
                        commissionCommand.Parameters.AddWithValue("@affiliateId", affiliateId);
                        commissionCommand.Parameters.AddWithValue("@orderId", orderId);
                        commissionCommand.Parameters.AddWithValue("@buyerId", buyerId);
                        commissionCommand.Parameters.AddWithValue("@orderAmount", total);
                        commissionCommand.Parameters.AddWithValue("@commissionRate", commissionRate);
                        commissionCommand.Parameters.AddWithValue("@commissionAmt", commissionAmount);
                        commissionCommand.ExecuteNonQuery();
                    }

                    using (var updateAffiliate = new SqlCommand("UPDATE affiliates SET total_earned = total_earned + @commissionAmt, balance = balance + @commissionAmt WHERE id = @affiliateId", connection, transaction))
                    {
                        updateAffiliate.Parameters.AddWithValue("@affiliateId", affiliateId);
                        updateAffiliate.Parameters.AddWithValue("@commissionAmt", commissionAmount);
                        updateAffiliate.ExecuteNonQuery();
                    }
                }
            }
        }

        private static void ReverseAffiliateCommission(SqlConnection connection, SqlTransaction transaction, int orderId)
        {
            var commissions = new List<Tuple<int, decimal>>();

            using (var commissionCommand = new SqlCommand(@"
SELECT affiliate_id, commission_amt
FROM affiliate_commissions
WHERE order_id = @orderId AND status = 'pending'", connection, transaction))
            {
                commissionCommand.Parameters.AddWithValue("@orderId", orderId);
                using (var reader = commissionCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        commissions.Add(Tuple.Create(
                            Convert.ToInt32(reader["affiliate_id"]),
                            Convert.ToDecimal(reader["commission_amt"])));
                    }
                }
            }

            foreach (var commission in commissions)
            {
                using (var updateAffiliate = new SqlCommand(@"
UPDATE affiliates
SET total_earned = CASE WHEN total_earned >= @amount THEN total_earned - @amount ELSE 0 END,
    balance = CASE WHEN balance >= @amount THEN balance - @amount ELSE 0 END
WHERE id = @affiliateId", connection, transaction))
                {
                    updateAffiliate.Parameters.AddWithValue("@affiliateId", commission.Item1);
                    updateAffiliate.Parameters.AddWithValue("@amount", commission.Item2);
                    updateAffiliate.ExecuteNonQuery();
                }
            }

            using (var updateCommission = new SqlCommand(@"
UPDATE affiliate_commissions
SET status = 'cancelled',
    note = N'Đơn hàng bị hủy, hoa hồng đã được hoàn lại.'
WHERE order_id = @orderId AND status = 'pending'", connection, transaction))
            {
                updateCommission.Parameters.AddWithValue("@orderId", orderId);
                updateCommission.ExecuteNonQuery();
            }
        }
    }
}
