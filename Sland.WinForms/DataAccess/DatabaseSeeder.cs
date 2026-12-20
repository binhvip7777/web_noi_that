using System;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.DataAccess
{
    public static class DatabaseSeeder
    {
        public static void EnsureSeedData()
        {
            EnsureOrderPaymentColumns();

            var categoriesCount = DbHelper.ToInt(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM categories"));
            var productsCount = DbHelper.ToInt(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM products"));

            if (categoriesCount > 0 && productsCount > 0)
            {
                return;
            }

            using (var connection = DbHelper.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var livingRoomCategoryId = EnsureCategory(connection, transaction, "Phong khach");
                        var bedroomCategoryId = EnsureCategory(connection, transaction, "Phong ngu");
                        var diningRoomCategoryId = EnsureCategory(connection, transaction, "Phong an");
                        var studyCategoryId = EnsureCategory(connection, transaction, "Hoc tap");

                        if (productsCount == 0)
                        {
                            InsertProduct(connection, transaction, "Giuong ngu cao cap", "Giuong ngu phong cach hien dai, lam tu go soi, phu hop cho phong ngu chung cu va biet thu.", 4500000M, 5850000M, "giuongngu2.jpg", bedroomCategoryId, "Go soi", "1.8m x 2m", "24 thang", 87);
                            InsertProduct(connection, transaction, "Giuong ngu cach tan", "Thiet ke nhe nhang, vat lieu than thien moi truong, tao cam giac am cung va thoai mai.", 3000000M, 3900000M, "giuongngu1.jpg", bedroomCategoryId, "Go MDF phu Melamine", "1.6m x 2m", "12 thang", 67);
                            InsertProduct(connection, transaction, "Ban an hien dai", "Bo ban an 4 ghe, mat ban chong tham nuoc, phu hop voi khong gian bep nho va vua.", 3500000M, 4550000M, "banan2.jpg", diningRoomCategoryId, "Go cao su tu nhien", "1.2m x 0.8m", "18 thang", 43);
                            InsertProduct(connection, transaction, "Ban an cach tan", "Bo ban an 6 ghe, chan ban cach dieu, la diem nhan cho phong an gia dinh.", 5000000M, null, "banan1.jpg", diningRoomCategoryId, "Go oc cho", "1.6m x 0.9m", "24 thang", 65);
                            InsertProduct(connection, transaction, "Tu quan ao hien dai", "Tu quan ao 3 canh mo, chia ngan hop ly, co thanh treo va den LED.", 7000000M, null, "tu2.jpg", bedroomCategoryId, "Go cong nghiep HDF", "1.8m x 2.2m", "24 thang", 23);
                            InsertProduct(connection, transaction, "Tu quan ao cach tan", "Tu lon 4 canh, ket hop ngan keo tien dung, phong cach Bac Au hien dai.", 6500000M, null, "tu1.webp", bedroomCategoryId, "Go soi nhap khau", "2m x 2.2m", "12 thang", 42);
                            InsertProduct(connection, transaction, "Sofa don gian", "Bo sofa doi nho gon, boc vai bo canvas, phu hop can ho mini hoac goc doc sach.", 6500000M, null, "sofa1.jpg", livingRoomCategoryId, "Khung go tram, vai bo", "1.8m x 0.8m", "12 thang", 12);
                            InsertProduct(connection, transaction, "Ban lam viec cach tan", "Ban lam viec goc co ngan keo va ke sach tich hop, toi uu cho nhu cau luu tru.", 3000000M, null, "banlamviec2.jpg", studyCategoryId, "Go MDF chong am", "1.4m x 0.6m", "18 thang", 25);
                            InsertProduct(connection, transaction, "Ban lam viec don gian", "Ban lam viec chan sat mat go don gian, phong cach cong nghiep, do ben cao.", 3200000M, null, "banlamviec1.jpg", studyCategoryId, "Mat go cong nghiep, chan sat", "1.2m x 0.6m", "12 thang", 21);
                            InsertProduct(connection, transaction, "Sofa cao cap", "Bo sofa phong khach mau trung tinh, thiet ke rong rai, dem em va de phoi noi that.", 8900000M, 10900000M, "sofa2.jpg", livingRoomCategoryId, "Khung go tu nhien", "2.3m x 0.9m", "24 thang", 14);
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

        private static void EnsureOrderPaymentColumns()
        {
            DbHelper.ExecuteNonQuery(@"IF COL_LENGTH('orders', 'payment_status') IS NULL
BEGIN
    ALTER TABLE orders ADD payment_status NVARCHAR(50) NULL;
END");

            DbHelper.ExecuteNonQuery(@"IF COL_LENGTH('orders', 'payment_status') IS NOT NULL
BEGIN
    UPDATE orders SET payment_status = @paymentStatus WHERE payment_status IS NULL;
END", new SqlParameter("@paymentStatus", PaymentStatuses.Unpaid));

            DbHelper.ExecuteNonQuery(@"IF COL_LENGTH('orders', 'payment_status') IS NOT NULL
BEGIN
    UPDATE orders SET payment_status = @paymentStatus WHERE payment_status = N'Chua thanh toan';
END", new SqlParameter("@paymentStatus", PaymentStatuses.Unpaid));

            DbHelper.ExecuteNonQuery(@"IF COL_LENGTH('orders', 'payment_status') IS NOT NULL
BEGIN
    ALTER TABLE orders ALTER COLUMN payment_status NVARCHAR(50) NOT NULL;
END");

            DbHelper.ExecuteNonQuery(@"IF COL_LENGTH('orders', 'paid_at') IS NULL
BEGIN
    ALTER TABLE orders ADD paid_at DATETIME NULL;
END");

            DbHelper.ExecuteNonQuery(@"IF COL_LENGTH('orders', 'payment_note') IS NULL
BEGIN
    ALTER TABLE orders ADD payment_note NVARCHAR(500) NULL;
END");

            DbHelper.ExecuteNonQuery(@"IF COL_LENGTH('orders', 'payment_proof_image') IS NULL
BEGIN
    ALTER TABLE orders ADD payment_proof_image NVARCHAR(500) NULL;
END");
        }

        private static int EnsureCategory(SqlConnection connection, SqlTransaction transaction, string name)
        {
            using (var command = new SqlCommand(@"
DECLARE @categoryId INT;
SELECT @categoryId = id FROM categories WHERE name = @name;

IF @categoryId IS NULL
BEGIN
    INSERT INTO categories(name) VALUES(@name);
    SET @categoryId = CONVERT(INT, SCOPE_IDENTITY());
END

SELECT @categoryId;", connection, transaction))
            {
                command.Parameters.AddWithValue("@name", name);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void InsertProduct(SqlConnection connection, SqlTransaction transaction, string name, string description, decimal price, decimal? oldPrice, string imageFile, int categoryId, string material, string dimensions, string warranty, int quantity)
        {
            using (var command = new SqlCommand(@"IF NOT EXISTS (SELECT 1 FROM products WHERE name = @name)
INSERT INTO products(name, description, price, old_price, image_url, category_id, material, dimensions, warranty, quantity)
VALUES(@name, @description, @price, @oldPrice, @imageUrl, @categoryId, @material, @dimensions, @warranty, @quantity)", connection, transaction))
            {
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@description", description);
                command.Parameters.AddWithValue("@price", price);
                command.Parameters.AddWithValue("@oldPrice", (object)oldPrice ?? DBNull.Value);
                command.Parameters.AddWithValue("@imageUrl", "picture/" + imageFile);
                command.Parameters.AddWithValue("@categoryId", categoryId);
                command.Parameters.AddWithValue("@material", material);
                command.Parameters.AddWithValue("@dimensions", dimensions);
                command.Parameters.AddWithValue("@warranty", warranty);
                command.Parameters.AddWithValue("@quantity", quantity);
                command.ExecuteNonQuery();
            }
        }
    }
}
