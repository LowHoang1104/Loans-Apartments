namespace LabAuth.Models.ReponseDTOs
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string TypeRole { get; set; }
    }
}
