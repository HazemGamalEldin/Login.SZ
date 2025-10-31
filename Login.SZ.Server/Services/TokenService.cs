using Login.SZ.Server.Entities;
using Login.SZ.Server.Services.Contract;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Login.SZ.Server.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> CreateTokenAsync(AppUser user, UserManager<AppUser> userManager)
        {
            var authclaims = new List<Claim>();
            
            // Only add claims for non-null values
            if (!string.IsNullOrEmpty(user.Email))
            {
                authclaims.Add(new Claim(ClaimTypes.Email, user.Email));
            }
            
            if (!string.IsNullOrEmpty(user.DisplayName))
            {
                authclaims.Add(new Claim(ClaimTypes.GivenName, user.DisplayName));
            }
            
            if (!string.IsNullOrEmpty(user.PhoneNumber))
            {
                authclaims.Add(new Claim(ClaimTypes.MobilePhone, user.PhoneNumber));
            }

            var userRules = await userManager.GetRolesAsync(user);

            foreach (var role in userRules)
            {
                if (!string.IsNullOrEmpty(role))
                {
                    authclaims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.Now.AddDays(double.Parse(_configuration["Jwt:DurationInDay"])),
                claims: authclaims,
                signingCredentials: new SigningCredentials(authKey, SecurityAlgorithms.HmacSha256Signature)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
