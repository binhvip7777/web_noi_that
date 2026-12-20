using System;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;
using Sland.WinForms.Models;

namespace Sland.WinForms.DataAccess
{
    public class AuthRepository
    {
        public UserSession Login(string usernameOrEmail, string password)
        {
            const string sql = @"
SELECT TOP 1 id, username, email, role, full_name, phone, referred_by, password, is_locked
FROM users
WHERE username = @username OR email = @username";

            using (var connection = DbHelper.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@username", usernameOrEmail.Trim());
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new ApplicationException("Tài khoản không tồn tại.");
                    }

                    if (Convert.ToBoolean(reader["is_locked"]))
                    {
                        throw new ApplicationException("Tài khoản đang bị khóa.");
                    }

                    var userId = Convert.ToInt32(reader["id"]);
                    var storedPassword = Convert.ToString(reader["password"]);
                    var verifyResult = PasswordHelper.VerifyDetailed(password, storedPassword);
                    if (verifyResult.HasInvalidStoredPassword)
                    {
                        throw new ApplicationException("Mật khẩu trong hệ thống không hợp lệ hoặc dữ liệu bị lỗi.");
                    }

                    if (!verifyResult.Success)
                    {
                        throw new ApplicationException("Mật khẩu không đúng.");
                    }

                    if (verifyResult.NeedsRehash)
                    {
                        UpgradePasswordHash(userId, password);
                    }

                    return new UserSession
                    {
                        Id = userId,
                        Username = Convert.ToString(reader["username"]),
                        Email = Convert.ToString(reader["email"]),
                        Role = Convert.ToString(reader["role"]),
                        FullName = DbHelper.ToText(reader["full_name"]),
                        Phone = DbHelper.ToText(reader["phone"]),
                        ReferredBy = DbHelper.ToText(reader["referred_by"])
                    };
                }
            }
        }

        private static void UpgradePasswordHash(int userId, string plainPassword)
        {
            const string sql = "UPDATE users SET password = @password, updated_at = GETDATE() WHERE id = @id";
            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@id", userId),
                new SqlParameter("@password", PasswordHelper.Hash(plainPassword)));
        }

        public void Register(string fullName, string username, string email, string phone, DateTime birthday, string gender, string password, string affiliateRef)
        {
            const string existsSql = "SELECT COUNT(1) FROM users WHERE username = @username OR email = @email";
            var exists = Convert.ToInt32(DbHelper.ExecuteScalar(existsSql,
                new SqlParameter("@username", username.Trim()),
                new SqlParameter("@email", email.Trim())));

            if (exists > 0)
            {
                throw new ApplicationException("Tên đăng nhập hoặc email đã tồn tại.");
            }

            const string insertSql = @"
INSERT INTO users(full_name, username, email, phone, birthday, gender, password, role, created_at, referred_by, is_locked)
VALUES(@fullName, @username, @email, @phone, @birthday, @gender, @password, 'user', GETDATE(), NULLIF(@referredBy, ''), 0)";

            DbHelper.ExecuteNonQuery(insertSql,
                new SqlParameter("@fullName", fullName.Trim()),
                new SqlParameter("@username", username.Trim()),
                new SqlParameter("@email", email.Trim()),
                new SqlParameter("@phone", phone.Trim()),
                new SqlParameter("@birthday", birthday),
                new SqlParameter("@gender", (object)gender ?? DBNull.Value),
                new SqlParameter("@password", PasswordHelper.Hash(password)),
                new SqlParameter("@referredBy", affiliateRef ?? string.Empty));
        }
    }
}
