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

        // Foreign Key tới Role (ở DB khác)
        public int RoleID { get; set; }
        
        // Optional fields for Lanlord
        public string? PhoneNumber { get; set; }
        public string? AccountNumber { get; set; }
        public string? VerificationStatus { get; set; } // 'Pending', 'Verified' - chỉ dùng cho Lanlord
        
        // Optional field for Admin
        public DateTime? LastLogin { get; set; }
    }
}
