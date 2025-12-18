using System.Text.Json.Serialization;

namespace LabService.Models.DTOs
{
    public class CreateCommentDto
    {
        // Được gán từ JWT Claims trong Controller, không cho client gửi
        [JsonIgnore]
        public int UserID { get; set; }

        public int HouseID { get; set; }
        public byte Rating { get; set; } // 1-5 sao
        public string Content { get; set; }
    }
}

