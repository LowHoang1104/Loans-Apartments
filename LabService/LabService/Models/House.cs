namespace LabService.Models
{
    public class House
    {
        public int HouseID { get; set; }

        // External FK (từ Auth Service)
        public int LanlordID { get; set; }

        public string Address { get; set; }
        public string City { get; set; }
        public decimal Price { get; set; }
        public int? Area { get; set; } // Diện tích (m2)
        public string Description { get; set; }
        public string Status { get; set; } // 'Available', 'Rented'
        public DateTime DatePosted { get; set; }

        // Navigation Property nội bộ
        public ICollection<Comment> Comments { get; set; }
    }
}
