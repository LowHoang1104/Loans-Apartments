using LabService.Services.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace LabService.Services
{
    public class AuthServiceClient : IAuthServiceClient
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AuthServiceClient> _logger;

        public AuthServiceClient(IHttpClientFactory httpClientFactory, ILogger<AuthServiceClient> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<string?> GetLanlordNameAsync(int lanlordId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("AuthService");
                // Giả sử Auth Service có endpoint GET /api/lanlords/{id}/name
                // Hoặc có thể trả về full info và lấy name từ đó
                var response = await client.GetAsync($"/api/lanlords/{lanlordId}/name");
                
                if (response.IsSuccessStatusCode)
                {
                    var name = await response.Content.ReadAsStringAsync();
                    return name.Trim('"'); // Remove quotes if JSON string
                }
                
                _logger.LogWarning("Failed to get Lanlord name for ID {LanlordId}. Status: {StatusCode}", 
                    lanlordId, response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Lanlord name for ID {LanlordId}", lanlordId);
                return null;
            }
        }

        public async Task<string?> GetUserNameAsync(int userId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("AuthService");
                // Giả sử Auth Service có endpoint GET /api/users/{id}/name
                var response = await client.GetAsync($"/api/users/{userId}/name");
                
                if (response.IsSuccessStatusCode)
                {
                    var name = await response.Content.ReadAsStringAsync();
                    return name.Trim('"'); // Remove quotes if JSON string
                }
                
                _logger.LogWarning("Failed to get User name for ID {UserId}. Status: {StatusCode}", 
                    userId, response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting User name for ID {UserId}", userId);
                return null;
            }
        }
    }
}

