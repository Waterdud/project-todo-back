using todo_project_b.DTOs;
using todo_project_b.Models;

namespace todo_project_b.Services;

public interface IAuthService
{
    Task<AuthResponse?> Register(RegisterRequest request);
    Task<AuthResponse?> Login(LoginRequest request);
    string GenerateJwtToken(User user);
}
