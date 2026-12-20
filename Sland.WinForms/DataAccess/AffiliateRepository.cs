using System;
using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.DataAccess
{
    public class AffiliateRepository
    {
        public DataTable GetAffiliates()
        {
            return DbHelper.GetDataTable(@"
SELECT a.id, u.username, a.user_id, a.ref_code, a.commission_rate, a.total_earned, a.total_withdrawn,
       a.balance, a.bank_name, a.bank_account, a.bank_owner, a.status, a.created_at
FROM affiliates a
LEFT JOIN users u ON a.user_id = u.id
ORDER BY a.id DESC");
        }

        public DataTable GetCommissions()
        {
            return DbHelper.GetDataTable(@"
SELECT ac.id, ac.affiliate_id, ac.order_id, ac.buyer_id, ac.order_amount, ac.commission_rate,
       ac.commission_amt, ac.type, ac.status, ac.note, ac.created_at, a.ref_code
FROM affiliate_commissions ac
LEFT JOIN affiliates a ON ac.affiliate_id = a.id
ORDER BY ac.id DESC");
        }

        public DataRow GetAffiliateByUserId(int userId)
        {
            var table = DbHelper.GetDataTable("SELECT TOP 1 * FROM affiliates WHERE user_id = @userId",
                new SqlParameter("@userId", userId));
            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public string RegisterAffiliate(int userId, string username, string bankName, string bankAccount, string bankOwner)
        {
            var existing = GetAffiliateByUserId(userId);
            if (existing != null)
            {
                return Convert.ToString(existing["ref_code"]);
            }

            var baseCode = string.Empty;
            foreach (var ch in username.ToUpperInvariant())
            {
                if (char.IsLetterOrDigit(ch))
                {
                    baseCode += ch;
                }
                if (baseCode.Length == 6)
                {
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(baseCode))
            {
                baseCode = "SLAND";
            }

            var random = new Random();
            var refCode = baseCode + random.Next(1000, 9999);
            while (DbHelper.ToInt(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM affiliates WHERE ref_code = @refCode", new SqlParameter("@refCode", refCode))) > 0)
            {
                refCode = baseCode + random.Next(1000, 9999);
            }

            DbHelper.ExecuteNonQuery(@"INSERT INTO affiliates(user_id, ref_code, commission_rate, total_earned, total_withdrawn, balance, bank_name, bank_account, bank_owner, status, created_at)
VALUES(@userId, @refCode, 5, 0, 0, 0, @bankName, @bankAccount, @bankOwner, 'pending', GETDATE())",
                new SqlParameter("@userId", userId),
                new SqlParameter("@refCode", refCode),
                new SqlParameter("@bankName", bankName),
                new SqlParameter("@bankAccount", bankAccount),
                new SqlParameter("@bankOwner", bankOwner));

            return refCode;
        }
    }
}
