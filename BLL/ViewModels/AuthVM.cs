namespace BLL.ViewModels
{
    public class LoginVM
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class TokenResponseVM
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime Expiration { get; set; }
    }

    public class RefreshTokenRequestVM
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
