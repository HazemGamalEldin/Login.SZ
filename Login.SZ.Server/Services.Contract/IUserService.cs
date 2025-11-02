using Login.SZ.Server.Dtos;

namespace Login.SZ.Server.Services.Contract
{
    public interface IUserService
    {
        Task<UserDto> LoginAsync(LoginDto loginDto);
        Task<UserDto> RegisterAsync(RegisterDto registerDto);
        
        Task<bool> CheckEmailExistAsync(string email);

    }
}
