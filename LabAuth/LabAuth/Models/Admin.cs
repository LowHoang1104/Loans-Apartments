namespace LabAuth.Models
{
    public class Admin
    {
        public int AdminID { get; set; }
        public string AdminName { get; set; }
        public string AdminEmail { get; set; }
        public string PasswordHash { get; set; }
        public DateTime LastLogin { get; set; }
    }
}
