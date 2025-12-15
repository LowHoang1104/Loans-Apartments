namespace LabService.Models
{
    public class Comment
    {
        public int CommentID { get; set; }

        // External FK (từ Auth Service)
        public int UserID { get; set; }

        // Internal FK (tới House)
        public int HouseID { get; set; }

        public byte Rating { get; set; } // 1-5 sao
        public string Content { get; set; }
        public DateTime DatePosted { get; set; }

        // Navigation Property nội bộ
        public House House { get; set; }
    }
}
