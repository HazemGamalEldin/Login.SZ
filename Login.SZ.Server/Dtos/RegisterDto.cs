using System.ComponentModel.DataAnnotations;

namespace Login.SZ.Server.Dtos
{
    public class RegisterDto
    {
     [Required]
  public string DisplayName { get; set; }

     [Required]
 [EmailAddress]
     public string Email { get; set; }

        [Required]
        [RegularExpression("(?=^.{6,10}$)(?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*()_+]).*$", 
            ErrorMessage = "Password must have 1 Uppercase, 1 Lowercase, 1 number, 1 non alphanumeric and at least 6 characters")]
        public string Password { get; set; }
    }
}