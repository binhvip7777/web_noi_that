using System;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.DataAccess
{
    public class MessageRepository
    {
        public int GetDefaultAdminId()
        {
            var value = DbHelper.ExecuteScalar("SELECT TOP 1 id FROM users WHERE role = 'admin' AND is_locked = 0 ORDER BY id ASC");
            return DbHelper.ToInt(value);
        }

        public DataTable GetAdminConversations(int adminId)
        {
            const string sql = @"
SELECT u.id AS user_id,
       u.username,
       u.full_name,
       u.phone,
       MAX(m.created_at) AS last_message_at,
       COUNT(1) AS total_messages
FROM messages m
INNER JOIN users u
    ON u.id = CASE WHEN m.sender_id = @adminId THEN m.receiver_id ELSE m.sender_id END
WHERE (m.sender_id = @adminId OR m.receiver_id = @adminId)
  AND u.id <> @adminId
GROUP BY u.id, u.username, u.full_name, u.phone
ORDER BY last_message_at DESC";

            return DbHelper.GetDataTable(sql, new SqlParameter("@adminId", adminId));
        }

        public DataTable GetConversation(int currentUserId, int otherUserId)
        {
            const string sql = @"
SELECT m.id,
       m.sender_id,
       sender.username AS sender_username,
       sender.full_name AS sender_full_name,
       m.receiver_id,
       receiver.username AS receiver_username,
       receiver.full_name AS receiver_full_name,
       m.message,
       m.created_at
FROM messages m
LEFT JOIN users sender ON sender.id = m.sender_id
LEFT JOIN users receiver ON receiver.id = m.receiver_id
WHERE (m.sender_id = @currentUserId AND m.receiver_id = @otherUserId)
   OR (m.sender_id = @otherUserId AND m.receiver_id = @currentUserId)
ORDER BY m.created_at ASC, m.id ASC";

            return DbHelper.GetDataTable(sql,
                new SqlParameter("@currentUserId", currentUserId),
                new SqlParameter("@otherUserId", otherUserId));
        }

        public void SendMessage(int senderId, int receiverId, string message)
        {
            if (senderId <= 0 || receiverId <= 0)
            {
                throw new ApplicationException("Không xác định được người gửi hoặc người nhận.");
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ApplicationException("Nội dung tin nhắn không được để trống.");
            }

            DbHelper.ExecuteNonQuery(@"
INSERT INTO messages(sender_id, receiver_id, message, created_at)
VALUES(@senderId, @receiverId, @message, GETDATE())",
                new SqlParameter("@senderId", senderId),
                new SqlParameter("@receiverId", receiverId),
                new SqlParameter("@message", message.Trim()));
        }
    }
}
