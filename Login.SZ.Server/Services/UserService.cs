using Login.SZ.Server.Data.Contexts;
using Login.SZ.Server.Dtos;
using Login.SZ.Server.Entities;
using Login.SZ.Server.Services.Contract;
using Microsoft.AspNetCore.Identity;

namespace Login.SZ.Server.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly StoreIdentityDbContext _dbContext;

        public UserService(
        UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
   ITokenService tokenService,
  StoreIdentityDbContext dbContext)
        {
    _userManager = userManager;
   _signInManager = signInManager;
 _tokenService = tokenService;
     _dbContext = dbContext;
        }

        public async Task<UserDto> LoginAsync(LoginDto loginDto)
        {
            // Check if user exists
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            // If user doesn't exist, check if there's a pending verification
            if (user == null)
            {
                

                return null;
            }

            // Check password
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (!result.Succeeded) return null;

            return new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await _tokenService.CreateTokenAsync(user, _userManager),
                RequiresVerification = false
            };
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
   if (await CheckEmailExistAsync(registerDto.Email))
            {
           return null;
      }

          var user = new AppUser
            {
          DisplayName = registerDto.DisplayName,
   Email = registerDto.Email,
             UserName = registerDto.Email
     };

    var result = await _userManager.CreateAsync(user, registerDto.Password);

       if (!result.Succeeded) return null;

            return new UserDto
     {
     DisplayName = user.DisplayName,
          Email = user.Email,
        Token = await _tokenService.CreateTokenAsync(user, _userManager)
            };
        }

        public async Task<bool> CheckEmailExistAsync(string email)
     {
            // Check in both registered users and pending registrations
            var userExists = await _userManager.FindByEmailAsync(email) is not null;
            

            return userExists ;
        }

    
    }
}
