using TeachCRM.AuthService.DTOs;

namespace TeachCRM.AuthService.Services
{
    public interface IAuthService
    {
        Task<string> Register(UserRegisterDto dto);
        Task<string> Login(UserRegisterDto dto);
    }
}
