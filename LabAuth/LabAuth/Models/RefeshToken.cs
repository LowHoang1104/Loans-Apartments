namespace LabAuth.Models
{
    public class RefeshToken
    {
        public int Id { get; set; }
        public String NameRole { get; set; }
        public int RequestNameRoleId { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRevoked { get; set; } = false;
    }
}
