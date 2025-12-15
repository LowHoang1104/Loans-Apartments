namespace LabAuth.Models
{
    public class Lanlord
    {
        public int LanlordID { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string AccountNumber { get; set; }
        public string VerificationStatus { get; set; } // 'Pending', 'Verified'
    }
}
