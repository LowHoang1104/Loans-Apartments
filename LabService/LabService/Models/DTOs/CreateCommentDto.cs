namespace LabService.Models.DTOs
{
    public class CreateCommentDto
    {
        public int UserID { get; set; } // Được gán từ JWT Claims trong Controller, không cần client gửi
        public int HouseID { get; set; }
        public byte Rating { get; set; } // 1-5 sao
        public string Content { get; set; }
    }
}

