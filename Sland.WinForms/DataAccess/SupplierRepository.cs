using System;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.DataAccess
{
    public class SupplierRepository
    {
        public DataTable GetSuppliers(string keyword)
        {
            EnsureTable();

            var sql = @"
SELECT id, name, phone, email, address, note, is_active, created_at, updated_at
FROM suppliers
WHERE 1 = 1";

            using (var connection = DbHelper.CreateConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += " AND (name LIKE @keyword OR phone LIKE @keyword OR email LIKE @keyword OR address LIKE @keyword)";
                    command.Parameters.AddWithValue("@keyword", "%" + keyword.Trim() + "%");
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

        public void Save(int id, string name, string phone, string email, string address, string note, bool isActive)
        {
            EnsureTable();

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ApplicationException("Tên nhà cung cấp không được để trống.");
            }

            if (id == 0)
            {
                DbHelper.ExecuteNonQuery(@"
INSERT INTO suppliers(name, phone, email, address, note, is_active, created_at)
VALUES(@name, @phone, @email, @address, @note, @isActive, GETDATE())",
                    new SqlParameter("@name", name.Trim()),
                    new SqlParameter("@phone", (object)phone ?? DBNull.Value),
                    new SqlParameter("@email", (object)email ?? DBNull.Value),
                    new SqlParameter("@address", (object)address ?? DBNull.Value),
                    new SqlParameter("@note", (object)note ?? DBNull.Value),
                    new SqlParameter("@isActive", isActive));
                return;
            }

            DbHelper.ExecuteNonQuery(@"
UPDATE suppliers
SET name = @name,
    phone = @phone,
    email = @email,
    address = @address,
    note = @note,
    is_active = @isActive,
    updated_at = GETDATE()
WHERE id = @id",
                new SqlParameter("@id", id),
                new SqlParameter("@name", name.Trim()),
                new SqlParameter("@phone", (object)phone ?? DBNull.Value),
                new SqlParameter("@email", (object)email ?? DBNull.Value),
                new SqlParameter("@address", (object)address ?? DBNull.Value),
                new SqlParameter("@note", (object)note ?? DBNull.Value),
                new SqlParameter("@isActive", isActive));
        }

        public void Delete(int id)
        {
            EnsureTable();
            DbHelper.ExecuteNonQuery("DELETE FROM suppliers WHERE id = @id", new SqlParameter("@id", id));
        }

        private static void EnsureTable()
        {
            DbHelper.ExecuteNonQuery(@"
IF OBJECT_ID(N'dbo.suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE suppliers (
        id INT IDENTITY(1,1) PRIMARY KEY,
        name NVARCHAR(255) NOT NULL,
        phone NVARCHAR(50) NULL,
        email NVARCHAR(255) NULL,
        address NVARCHAR(500) NULL,
        note NVARCHAR(MAX) NULL,
        is_active BIT NOT NULL DEFAULT 1,
        created_at DATETIME NOT NULL DEFAULT GETDATE(),
        updated_at DATETIME NULL
    )
END");
        }
    }
}
