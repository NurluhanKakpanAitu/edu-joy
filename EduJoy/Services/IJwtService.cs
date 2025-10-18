using EduJoy.Models;

namespace EduJoy.Services;

public interface IJwtService
{
    string GenerateToken(ApplicationUser user, string role);
}
