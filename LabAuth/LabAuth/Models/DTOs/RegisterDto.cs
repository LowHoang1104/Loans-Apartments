namespace LabAuth.Models.DTOs
{
    public class RegisterDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; } // Chỉ bắt buộc cho Lanlord
        public string UserType { get; set; } // 'Student' hoặc 'Lanlord'
    }
}
