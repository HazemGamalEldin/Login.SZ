using Login.SZ.Server.Dtos;

namespace Login.SZ.Server.Services.Contract
{
    public interface IUserService
    {
        Task<UserDto> LoginAsync(LoginDto loginDto);
        
        Task<bool> CheckEmailExistAsync(string email);

    }
}
