namespace LabAuth.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? SocialID { get; set; } // Facebook/Google ID
        public DateTime DateCreated { get; set; }
        public string UserType { get; set; } // 'Student', 'General'
    }
}
