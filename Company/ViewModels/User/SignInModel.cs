namespace Company.ViewModels.User
{
    public class SignInModel
    {
        public required string UserEmail { get; set; }
        public required string UserPassword { get; set; }
        public bool RememberMe { get; set; } = true;

    }
}
