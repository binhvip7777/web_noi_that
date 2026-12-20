using System;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;
using Sland.WinForms.Models;

namespace Sland.WinForms.DataAccess
{
    public class UserAddressRepository
    {
        public DataTable GetAddresses(int userId)
        {
            return DbHelper.GetDataTable(@"SELECT id, user_id, full_name, phone, province, district, ward, address_line, is_default, created_at
FROM user_addresses
WHERE user_id = @userId
ORDER BY is_default DESC, id DESC", new SqlParameter("@userId", userId));
        }

        public DataRow GetDefaultAddress(int userId)
        {
            var table = DbHelper.GetDataTable(@"SELECT TOP 1 id, user_id, full_name, phone, province, district, ward, address_line, is_default, created_at
FROM user_addresses
WHERE user_id = @userId
ORDER BY is_default DESC, id DESC", new SqlParameter("@userId", userId));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public void Save(int id, int userId, string fullName, string phone, string province, string district, string ward, string addressLine, bool isDefault)
        {
            using (var connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        if (isDefault)
                        {
                            using (var resetCommand = new SqlCommand("UPDATE user_addresses SET is_default = 0 WHERE user_id = @userId", connection, transaction))
                            {
                                resetCommand.Parameters.AddWithValue("@userId", userId);
                                resetCommand.ExecuteNonQuery();
                            }
                        }

                        if (id == 0)
                        {
                            using (var insertCommand = new SqlCommand(@"INSERT INTO user_addresses(user_id, full_name, phone, province, district, ward, address_line, is_default, created_at)
VALUES(@userId, @fullName, @phone, @province, @district, @ward, @addressLine, @isDefault, GETDATE())", connection, transaction))
                            {
                                insertCommand.Parameters.AddWithValue("@userId", userId);
                                insertCommand.Parameters.AddWithValue("@fullName", fullName);
                                insertCommand.Parameters.AddWithValue("@phone", phone);
                                insertCommand.Parameters.AddWithValue("@province", province);
                                insertCommand.Parameters.AddWithValue("@district", district);
                                insertCommand.Parameters.AddWithValue("@ward", ward);
                                insertCommand.Parameters.AddWithValue("@addressLine", addressLine);
                                insertCommand.Parameters.AddWithValue("@isDefault", isDefault);
                                insertCommand.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var updateCommand = new SqlCommand(@"UPDATE user_addresses
SET full_name = @fullName, phone = @phone, province = @province, district = @district,
    ward = @ward, address_line = @addressLine, is_default = @isDefault
WHERE id = @id AND user_id = @userId", connection, transaction))
                            {
                                updateCommand.Parameters.AddWithValue("@id", id);
                                updateCommand.Parameters.AddWithValue("@userId", userId);
                                updateCommand.Parameters.AddWithValue("@fullName", fullName);
                                updateCommand.Parameters.AddWithValue("@phone", phone);
                                updateCommand.Parameters.AddWithValue("@province", province);
                                updateCommand.Parameters.AddWithValue("@district", district);
                                updateCommand.Parameters.AddWithValue("@ward", ward);
                                updateCommand.Parameters.AddWithValue("@addressLine", addressLine);
                                updateCommand.Parameters.AddWithValue("@isDefault", isDefault);
                                updateCommand.ExecuteNonQuery();
                            }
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

        public void Delete(int id, int userId)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM user_addresses WHERE id = @id AND user_id = @userId",
                new SqlParameter("@id", id),
                new SqlParameter("@userId", userId));
        }

        public void SetDefault(int id, int userId)
        {
            using (var connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var resetCommand = new SqlCommand("UPDATE user_addresses SET is_default = 0 WHERE user_id = @userId", connection, transaction))
                        {
                            resetCommand.Parameters.AddWithValue("@userId", userId);
                            resetCommand.ExecuteNonQuery();
                        }

                        using (var updateCommand = new SqlCommand("UPDATE user_addresses SET is_default = 1 WHERE id = @id AND user_id = @userId", connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@id", id);
                            updateCommand.Parameters.AddWithValue("@userId", userId);
                            updateCommand.ExecuteNonQuery();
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
    }
}
