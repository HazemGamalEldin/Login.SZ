using Login.SZ.Server.Entities;
using Microsoft.AspNetCore.Identity;

namespace Login.SZ.Server.Services.Contract
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(AppUser user, UserManager<AppUser> userManager);
    }
}
