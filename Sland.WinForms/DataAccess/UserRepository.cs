using System;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;
using Sland.WinForms.Models;

namespace Sland.WinForms.DataAccess
{
    public class UserRepository
    {
        public DataTable GetUsers(string keyword, string role)
        {
            var sql = @"
SELECT id, username, email, role, is_locked, full_name, phone, birthday, gender, avatar, referred_by, created_at
FROM users
WHERE 1 = 1";

            using (var connection = DbHelper.CreateConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += " AND (username LIKE @keyword OR email LIKE @keyword OR full_name LIKE @keyword)";
                    command.Parameters.AddWithValue("@keyword", "%" + keyword.Trim() + "%");
                }

                if (!string.IsNullOrWhiteSpace(role) && role != FilterValues.All)
                {
                    sql += " AND role = @role";
                    command.Parameters.AddWithValue("@role", role);
                }

                sql += " ORDER BY id DESC";
                command.CommandText = sql;

                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public void Save(UserModel model)
        {
            if (model.Id == 0)
            {
                const string insertSql = @"
INSERT INTO users(username, email, password, role, is_locked, full_name, phone, birthday, gender, avatar, created_at, referred_by)
VALUES(@username, @email, @password, @role, @isLocked, @fullName, @phone, @birthday, @gender, @avatar, GETDATE(), NULLIF(@referredBy, ''))";

                DbHelper.ExecuteNonQuery(insertSql,
                    new SqlParameter("@username", model.Username),
                    new SqlParameter("@email", model.Email),
                    new SqlParameter("@password", PasswordHelper.Hash(model.Password)),
                    new SqlParameter("@role", model.Role),
                    new SqlParameter("@isLocked", model.IsLocked),
                    new SqlParameter("@fullName", (object)model.FullName ?? DBNull.Value),
                    new SqlParameter("@phone", (object)model.Phone ?? DBNull.Value),
                    new SqlParameter("@birthday", model.Birthday.HasValue ? (object)model.Birthday.Value : DBNull.Value),
                    new SqlParameter("@gender", (object)model.Gender ?? DBNull.Value),
                    new SqlParameter("@avatar", (object)model.Avatar ?? DBNull.Value),
                    new SqlParameter("@referredBy", model.ReferredBy ?? string.Empty));
            }
            else
            {
                const string updateSql = @"
UPDATE users
SET email = @email,
    role = @role,
    is_locked = @isLocked,
    full_name = @fullName,
    phone = @phone,
    birthday = @birthday,
    gender = @gender,
    avatar = @avatar,
    referred_by = NULLIF(@referredBy, ''),
    updated_at = GETDATE()
WHERE id = @id";

                DbHelper.ExecuteNonQuery(updateSql,
                    new SqlParameter("@id", model.Id),
                    new SqlParameter("@email", model.Email),
                    new SqlParameter("@role", model.Role),
                    new SqlParameter("@isLocked", model.IsLocked),
                    new SqlParameter("@fullName", (object)model.FullName ?? DBNull.Value),
                    new SqlParameter("@phone", (object)model.Phone ?? DBNull.Value),
                    new SqlParameter("@birthday", model.Birthday.HasValue ? (object)model.Birthday.Value : DBNull.Value),
                    new SqlParameter("@gender", (object)model.Gender ?? DBNull.Value),
                    new SqlParameter("@avatar", (object)model.Avatar ?? DBNull.Value),
                    new SqlParameter("@referredBy", model.ReferredBy ?? string.Empty));

                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    ChangePassword(model.Id, model.Password);
                }
            }
        }

        public void ChangePassword(int userId, string newPassword)
        {
            DbHelper.ExecuteNonQuery("UPDATE users SET password = @password, updated_at = GETDATE() WHERE id = @id",
                new SqlParameter("@id", userId),
                new SqlParameter("@password", PasswordHelper.Hash(newPassword)));
        }

        public void UpdateProfile(UserSession session, string fullName, string phone, DateTime? birthday, string gender)
        {
            DbHelper.ExecuteNonQuery(@"UPDATE users SET full_name = @fullName, phone = @phone, birthday = @birthday, gender = @gender, updated_at = GETDATE() WHERE id = @id",
                new SqlParameter("@id", session.Id),
                new SqlParameter("@fullName", (object)fullName ?? DBNull.Value),
                new SqlParameter("@phone", (object)phone ?? DBNull.Value),
                new SqlParameter("@birthday", birthday.HasValue ? (object)birthday.Value : DBNull.Value),
                new SqlParameter("@gender", (object)gender ?? DBNull.Value));
        }
    }
}
