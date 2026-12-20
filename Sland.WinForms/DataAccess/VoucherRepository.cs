using System;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;
using Sland.WinForms.Models;

namespace Sland.WinForms.DataAccess
{
    public class VoucherRepository
    {
        public DataTable GetVouchers()
        {
            return DbHelper.GetDataTable("SELECT id, code, discount_type, discount_value, min_order, max_uses, used_count, expires_at, is_active, created_at FROM vouchers ORDER BY id DESC");
        }

        public VoucherApplyResult ApplyVoucher(string code, decimal total)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return new VoucherApplyResult
                {
                    Success = false,
                    Message = "Chưa nhập mã giảm giá.",
                    FinalTotal = total
                };
            }

            const string sql = @"
SELECT TOP 1 code, discount_type, discount_value, min_order, max_uses, used_count, expires_at, is_active
FROM vouchers
WHERE UPPER(code) = UPPER(@code) AND is_active = 1";

            using (var connection = DbHelper.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@code", code.Trim().ToUpperInvariant());
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return new VoucherApplyResult
                        {
                            Success = false,
                            Message = "Mã giảm giá không tồn tại hoặc đã vô hiệu hóa.",
                            FinalTotal = total
                        };
                    }

                    var expiresAt = reader["expires_at"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["expires_at"]);
                    if (expiresAt.HasValue && expiresAt.Value.Date < DateTime.Today)
                    {
                        return new VoucherApplyResult
                        {
                            Success = false,
                            Message = "Mã giảm giá đã hết hạn.",
                            FinalTotal = total
                        };
                    }

                    var maxUses = Convert.ToInt32(reader["max_uses"]);
                    var usedCount = Convert.ToInt32(reader["used_count"]);
                    if (maxUses > 0 && usedCount >= maxUses)
                    {
                        return new VoucherApplyResult
                        {
                            Success = false,
                            Message = "Mã giảm giá đã hết lượt sử dụng.",
                            FinalTotal = total
                        };
                    }

                    var minOrder = Convert.ToDecimal(reader["min_order"]);
                    if (total < minOrder)
                    {
                        return new VoucherApplyResult
                        {
                            Success = false,
                            Message = string.Format("Đơn hàng tối thiểu {0:N0} để dùng mã này.", minOrder),
                            FinalTotal = total
                        };
                    }

                    var discountType = Convert.ToString(reader["discount_type"]);
                    var discountValue = Convert.ToDecimal(reader["discount_value"]);
                    var discount = discountType == "percent"
                        ? Math.Round(total * discountValue / 100M, 0)
                        : discountValue;

                    if (discount > total)
                    {
                        discount = total;
                    }

                    return new VoucherApplyResult
                    {
                        Success = true,
                        Message = "Áp dụng mã giảm giá thành công.",
                        Code = Convert.ToString(reader["code"]),
                        Discount = discount,
                        FinalTotal = total - discount
                    };
                }
            }
        }

        public void Save(DataRow row)
        {
            if (Convert.ToInt32(row["id"]) == 0)
            {
                DbHelper.ExecuteNonQuery(@"INSERT INTO vouchers(code, discount_type, discount_value, min_order, max_uses, used_count, expires_at, is_active, created_at)
VALUES(@code, @discountType, @discountValue, @minOrder, @maxUses, @usedCount, @expiresAt, @isActive, GETDATE())",
                    new SqlParameter("@code", row["code"]),
                    new SqlParameter("@discountType", row["discount_type"]),
                    new SqlParameter("@discountValue", row["discount_value"]),
                    new SqlParameter("@minOrder", row["min_order"]),
                    new SqlParameter("@maxUses", row["max_uses"]),
                    new SqlParameter("@usedCount", row["used_count"]),
                    new SqlParameter("@expiresAt", row["expires_at"] == DBNull.Value ? (object)DBNull.Value : row["expires_at"]),
                    new SqlParameter("@isActive", row["is_active"]));
            }
            else
            {
                DbHelper.ExecuteNonQuery(@"UPDATE vouchers SET code = @code, discount_type = @discountType, discount_value = @discountValue,
min_order = @minOrder, max_uses = @maxUses, used_count = @usedCount, expires_at = @expiresAt, is_active = @isActive WHERE id = @id",
                    new SqlParameter("@id", row["id"]),
                    new SqlParameter("@code", row["code"]),
                    new SqlParameter("@discountType", row["discount_type"]),
                    new SqlParameter("@discountValue", row["discount_value"]),
                    new SqlParameter("@minOrder", row["min_order"]),
                    new SqlParameter("@maxUses", row["max_uses"]),
                    new SqlParameter("@usedCount", row["used_count"]),
                    new SqlParameter("@expiresAt", row["expires_at"] == DBNull.Value ? (object)DBNull.Value : row["expires_at"]),
                    new SqlParameter("@isActive", row["is_active"]));
            }
        }
    }
}
