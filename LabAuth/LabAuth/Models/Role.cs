namespace LabAuth.Models
{
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; } // "Student", "Lanlord", "Admin"
        public string Description { get; set; }
    }
}
