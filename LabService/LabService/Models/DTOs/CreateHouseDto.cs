namespace LabService.Models.DTOs
{
    public class CreateHouseDto
    {
        public int LanlordID { get; set; } // Được gán từ JWT Claims trong Controller, không cần client gửi
        public string Address { get; set; }
        public string City { get; set; }
        public decimal Price { get; set; }
        public int? Area { get; set; }
        public string Description { get; set; }
    }
}
