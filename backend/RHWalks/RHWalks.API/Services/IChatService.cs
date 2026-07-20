namespace RHWalks.API.Services
{
    public interface IChatService
    {
        Task<string> GetReplyAsync(string userMessage);
    }
}