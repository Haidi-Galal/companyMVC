using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace Company.ViewModels.User
{
    public class User
    {

        public required string FirstName { get; set; }= ""; 
        public required string LastName { get; set; } = "";
        public bool IsAgree { get; set; }
        public required string UserName { get; set; } = "";

        [RegexStringValidator(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")]
        public required string Email { get; set; } = "";
        public required string Password { get; set; } = "";
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match. Please try again.")]

        public required string ConfirmPassword { get; set; } = "";

        public SignInModel? SignInModel { get; set; }

    }
}
