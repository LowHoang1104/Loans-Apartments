namespace LabService.Services.Interfaces
{
    public interface IAuthServiceClient
    {
        Task<string?> GetLanlordNameAsync(int lanlordId);
        Task<string?> GetUserNameAsync(int userId);
    }
}

