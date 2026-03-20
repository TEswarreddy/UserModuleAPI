using UserModuleAPI.Models;
namespace UserModuleAPI.Helpers
{
    public interface IJwtHelper
    {
        string GenerateToken(
            User user,
            List<string> roles,
            List<string> permissions);
    }
}