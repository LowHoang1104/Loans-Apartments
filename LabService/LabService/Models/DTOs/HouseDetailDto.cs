namespace LabService.Models.DTOs
{
    public class HouseDetailDto
    {
        public int HouseID { get; set; }
        public string Address { get; set; }
        public decimal Price { get; set; }
        public string LanlordName { get; set; } // Dữ liệu lấy từ Auth Service
        public decimal AverageRating { get; set; }
        public List<CommentDto> Comments { get; set; }
    }
}
