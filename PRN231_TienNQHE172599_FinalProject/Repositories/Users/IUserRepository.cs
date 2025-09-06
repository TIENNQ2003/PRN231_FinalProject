using BusinessObject.DTO.User;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Users
{
    public interface IUserRepository
    {
        Task SaveUserAsync(User p);
        Task<User?> GetUserByIdAsync(int id);
        Task DeleteUserAsync(int id);
        Task UpdateUserAsync(User p);
        Task ChangePasswordAsync(ChangePasswordRequest request);
        Task<List<UserViewModel>> GetUsersAsync();
        Task<TokenViewModel> Login(LoginRequest request);
    }
}
