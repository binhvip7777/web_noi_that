namespace Sland.WinForms.Models
{
    public class UserSession
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string ReferredBy { get; set; }
    }
}
