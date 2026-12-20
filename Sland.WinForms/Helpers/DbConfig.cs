using System.Configuration;

namespace Sland.WinForms.Helpers
{
    public static class DbConfig
    {
        public static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["DefaultConnection"];
                return setting == null ? string.Empty : setting.ConnectionString;
            }
        }
    }
}
