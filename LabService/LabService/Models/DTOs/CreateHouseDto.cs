using System.Text.Json.Serialization;

namespace LabService.Models.DTOs
{
    public class CreateHouseDto
    {
        // Được gán từ JWT Claims trong Controller, không cho client gửi
        [JsonIgnore]
        public int LanlordID { get; set; }

        public string Address { get; set; }
        public string City { get; set; }
        public decimal Price { get; set; }
        public int? Area { get; set; }
        public string Description { get; set; }
    }
}
