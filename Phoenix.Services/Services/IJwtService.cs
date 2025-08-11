using Phoenix.Entities;

namespace Phoenix.Services
{
    public interface IJwtService
    {
        Task<string> GenerateAsync(User user);
    }
}