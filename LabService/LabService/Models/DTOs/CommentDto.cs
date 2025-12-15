namespace LabService.Models.DTOs
{
    public class CommentDto
    {
        public int CommentID { get; set; }
        public string UserName { get; set; } // Dữ liệu lấy từ Auth Service
        public byte Rating { get; set; }
        public string Content { get; set; }
    }
}
