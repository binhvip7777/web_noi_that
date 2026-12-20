using System;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.DataAccess
{
    public class ContactRepository
    {
        public void SaveContact(string fullName, string phone, string message)
        {
            DbHelper.ExecuteNonQuery("INSERT INTO contacts(full_name, phone, message, created_at, status) VALUES(@fullName, @phone, @message, GETDATE(), 'new')",
                new SqlParameter("@fullName", fullName),
                new SqlParameter("@phone", phone),
                new SqlParameter("@message", message));
        }

        public DataTable GetContacts()
        {
            return DbHelper.GetDataTable("SELECT id, full_name, phone, message, created_at, status FROM contacts ORDER BY id DESC");
        }

        public void UpdateStatus(int id, string status)
        {
            DbHelper.ExecuteNonQuery("UPDATE contacts SET status = @status WHERE id = @id",
                new SqlParameter("@id", id),
                new SqlParameter("@status", status));
        }
    }
}
