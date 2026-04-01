using BookshelfApi.DTOs.Auth;

namespace BookshelfApi.Services;

public interface IAuthService
{
    Task<AuthResponse> Register(RegisterRequest request);
    Task<AuthResponse> Login(LoginRequest request);
    Task<AuthResponse> GoogleLogin(GoogleLoginRequest request);
}
