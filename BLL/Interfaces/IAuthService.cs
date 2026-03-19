using BLL.ViewModels;

namespace BLL.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseVM> LoginAsync(LoginVM model);
        Task<TokenResponseVM> RefreshTokenAsync(RefreshTokenRequestVM model);
    }
}
