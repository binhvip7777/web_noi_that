using System;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;
using Sland.WinForms.Models;

namespace Sland.WinForms.DataAccess
{
    public class ProductRepository
    {
        public DataTable GetProducts(string keyword, int? categoryId, string priceRange, string sort)
        {
            var sql = @"
SELECT p.id, p.name, p.description, p.price, ISNULL(p.old_price, 0) AS old_price,
       p.image_url, p.category_id, c.name AS category_name, p.material, p.dimensions,
       p.warranty, p.quantity
FROM products p
LEFT JOIN categories c ON p.category_id = c.id
WHERE 1 = 1";

            using (var connection = DbHelper.CreateConnection())
            using (var command = new SqlCommand())
            {
                command.Connection = connection;

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += @"
 AND (
    p.name COLLATE Latin1_General_CI_AI LIKE @keyword
    OR p.description COLLATE Latin1_General_CI_AI LIKE @keyword
    OR c.name COLLATE Latin1_General_CI_AI LIKE @keyword
    OR p.material COLLATE Latin1_General_CI_AI LIKE @keyword
    OR p.dimensions COLLATE Latin1_General_CI_AI LIKE @keyword
    OR p.warranty COLLATE Latin1_General_CI_AI LIKE @keyword
 )";
                    command.Parameters.AddWithValue("@keyword", "%" + keyword.Trim() + "%");
                }

                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    sql += " AND p.category_id = @categoryId";
                    command.Parameters.AddWithValue("@categoryId", categoryId.Value);
                }

                switch (priceRange)
                {
                    case "duoi-2-trieu":
                        sql += " AND p.price < 2000000";
                        break;
                    case "2-den-5-trieu":
                        sql += " AND p.price BETWEEN 2000000 AND 5000000";
                        break;
                    case "5-den-10-trieu":
                        sql += " AND p.price BETWEEN 5000000 AND 10000000";
                        break;
                    case "tren-10-trieu":
                        sql += " AND p.price > 10000000";
                        break;
                }

                switch (sort)
                {
                    case "price_asc":
                        sql += " ORDER BY p.price ASC";
                        break;
                    case "price_desc":
                        sql += " ORDER BY p.price DESC";
                        break;
                    case "name_asc":
                        sql += " ORDER BY p.name ASC";
                        break;
                    default:
                        sql += " ORDER BY p.id DESC";
                        break;
                }

                command.CommandText = sql;
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public ProductModel GetById(int id)
        {
            const string sql = @"
SELECT TOP 1 id, name, description, price, ISNULL(old_price, 0) AS old_price,
       image_url, category_id, material, dimensions, warranty, quantity
FROM products
WHERE id = @id";

            using (var connection = DbHelper.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new ProductModel
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Name = DbHelper.ToText(reader["name"]),
                        Description = DbHelper.ToText(reader["description"]),
                        Price = Convert.ToDecimal(reader["price"]),
                        OldPrice = Convert.ToDecimal(reader["old_price"]),
                        ImageUrl = DbHelper.ToText(reader["image_url"]),
                        CategoryId = Convert.ToInt32(reader["category_id"]),
                        Material = DbHelper.ToText(reader["material"]),
                        Dimensions = DbHelper.ToText(reader["dimensions"]),
                        Warranty = DbHelper.ToText(reader["warranty"]),
                        Quantity = Convert.ToInt32(reader["quantity"])
                    };
                }
            }
        }

        public DataTable GetLowStockProducts(int threshold)
        {
            if (threshold < 0)
            {
                threshold = 0;
            }

            const string sql = @"
SELECT p.id, p.name, c.name AS category_name, p.quantity, p.price, p.material, p.dimensions, p.warranty
FROM products p
LEFT JOIN categories c ON p.category_id = c.id
WHERE p.quantity <= @threshold
ORDER BY p.quantity ASC, p.name ASC";

            return DbHelper.GetDataTable(sql, new SqlParameter("@threshold", threshold));
        }

        public void Save(ProductModel model)
        {
            if (model.Id == 0)
            {
                const string insertSql = @"
INSERT INTO products(name, description, price, old_price, image_url, category_id, material, dimensions, warranty, quantity)
VALUES(@name, @description, @price, @oldPrice, @imageUrl, @categoryId, @material, @dimensions, @warranty, @quantity)";

                DbHelper.ExecuteNonQuery(insertSql,
                    new SqlParameter("@name", model.Name),
                    new SqlParameter("@description", (object)model.Description ?? DBNull.Value),
                    new SqlParameter("@price", model.Price),
                    new SqlParameter("@oldPrice", model.OldPrice <= 0 ? (object)DBNull.Value : model.OldPrice),
                    new SqlParameter("@imageUrl", (object)model.ImageUrl ?? DBNull.Value),
                    new SqlParameter("@categoryId", model.CategoryId),
                    new SqlParameter("@material", (object)model.Material ?? DBNull.Value),
                    new SqlParameter("@dimensions", (object)model.Dimensions ?? DBNull.Value),
                    new SqlParameter("@warranty", (object)model.Warranty ?? DBNull.Value),
                    new SqlParameter("@quantity", model.Quantity));
            }
            else
            {
                const string updateSql = @"
UPDATE products
SET name = @name,
    description = @description,
    price = @price,
    old_price = @oldPrice,
    image_url = @imageUrl,
    category_id = @categoryId,
    material = @material,
    dimensions = @dimensions,
    warranty = @warranty,
    quantity = @quantity
WHERE id = @id";

                DbHelper.ExecuteNonQuery(updateSql,
                    new SqlParameter("@id", model.Id),
                    new SqlParameter("@name", model.Name),
                    new SqlParameter("@description", (object)model.Description ?? DBNull.Value),
                    new SqlParameter("@price", model.Price),
                    new SqlParameter("@oldPrice", model.OldPrice <= 0 ? (object)DBNull.Value : model.OldPrice),
                    new SqlParameter("@imageUrl", (object)model.ImageUrl ?? DBNull.Value),
                    new SqlParameter("@categoryId", model.CategoryId),
                    new SqlParameter("@material", (object)model.Material ?? DBNull.Value),
                    new SqlParameter("@dimensions", (object)model.Dimensions ?? DBNull.Value),
                    new SqlParameter("@warranty", (object)model.Warranty ?? DBNull.Value),
                    new SqlParameter("@quantity", model.Quantity));
            }
        }

        public void Delete(int id)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM products WHERE id = @id", new SqlParameter("@id", id));
        }
    }
}
