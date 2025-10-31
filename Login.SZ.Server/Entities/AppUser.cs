using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using IdentityUser = Microsoft.AspNetCore.Identity.IdentityUser;

namespace Login.SZ.Server.Entities
{
    public class AppUser : IdentityUser
    {
        public string DisplayName { get; set; }
    }
}
        