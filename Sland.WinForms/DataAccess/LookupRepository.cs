using System.Data;
using System.Data.SqlClient;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.DataAccess
{
    public class LookupRepository
    {
        public DataTable GetCategories()
        {
            return DbHelper.GetDataTable("SELECT id, name FROM categories ORDER BY name");
        }

        public DataTable GetRoles()
        {
            var table = new DataTable();
            table.Columns.Add("Value");
            table.Rows.Add("user");
            table.Rows.Add("admin");
            return table;
        }
    }
}
