namespace LabService.Models.DTOs
{
    /// <summary>
    /// DTO để cập nhật thông tin House
    /// </summary>
    public class UpdateHouseDto
    {
        public string? Address { get; set; }
        public string? City { get; set; }
        public decimal? Price { get; set; }
        public int? Area { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; } // 'Available', 'Rented'
    }
}

