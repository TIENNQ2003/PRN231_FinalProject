using BusinessObject.DTO.User;
using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Users
{
    public class UserRepository :IUserRepository
    {
        public async Task DeleteUserAsync(int id) => await UserDAO.DeleteUserAsync(id);
        public async Task SaveUserAsync(User p) => await UserDAO.SaveUserAsync(p);
        public async Task UpdateUserAsync(User p) => await UserDAO.UpdateUserAsync(p);
        public async Task<List<UserViewModel>> GetUsersAsync() => await UserDAO.GetUsersAsync();
        public async Task<User?> GetUserByIdAsync(int id) => await UserDAO.FindUserByIdAsync(id);
        public async Task<TokenViewModel> Login(LoginRequest request) => await UserDAO.Login(request);

        public async Task ChangePasswordAsync(ChangePasswordRequest request) => await UserDAO.ChangePasswordAsync(request);
        //public async Task<User?> FindUserByUserNamePassWordAsync(LoginRequest loginRequest) => await UserDAO.FindUserByUserNamePassWordAsync(loginRequest);
    }
}
