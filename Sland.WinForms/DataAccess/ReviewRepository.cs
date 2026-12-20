using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.DataAccess
{
    public class ReviewRepository
    {
        public void SaveReview(int userId, string content, int rating)
        {
            DbHelper.ExecuteNonQuery("INSERT INTO reviews(user_id, content, created_at, rating) VALUES(@userId, @content, GETDATE(), @rating)",
                new SqlParameter("@userId", userId),
                new SqlParameter("@content", content),
                new SqlParameter("@rating", rating));
        }

        public DataTable GetReviews()
        {
            return DbHelper.GetDataTable(@"
SELECT r.id, u.username, u.full_name, r.content, r.rating, r.created_at
FROM reviews r
LEFT JOIN users u ON r.user_id = u.id
ORDER BY r.id DESC");
        }
    }
}
