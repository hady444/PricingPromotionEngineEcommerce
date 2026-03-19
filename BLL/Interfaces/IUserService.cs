using BLL.ViewModels;

namespace BLL.Interfaces
{
    public interface IUserService
    {
        Task<string> CreateAsync(CreateUserVM model);
        Task<UserResponseVM> GetByIdAsync(string id);
        Task UpdateRolesAsync(string id, List<string> roles);
    }
}
