namespace LabService.Models.DTOs
{
    /// <summary>
    /// DTO để cập nhật thông tin Comment
    /// </summary>
    public class UpdateCommentDto
    {
        public byte? Rating { get; set; } // 1-5 sao
        public string? Content { get; set; }
    }
}

