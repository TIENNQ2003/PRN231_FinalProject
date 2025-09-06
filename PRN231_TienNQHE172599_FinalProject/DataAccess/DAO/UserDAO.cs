using BusinessObject.DTO.User;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class UserDAO
    {
        public static async Task<List<UserViewModel>> GetUsersAsync()
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Users.Where(x => x.IsDeleted == false).Select(x=>new UserViewModel
                {
                    UserId = x.UserId,
                    FullName = x.FullName,
                    Address=x.Address,
                    Phone = x.Phone,
                    Gender = x.Gender,
                    Email = x.Email,
                    UserName = x.UserName,
                    RoleId = x.RoleId,
                    Status = x.Status,
                    RoleName=x.Role.RoleName

                }).ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<User?> FindUserByIdAsync(int id)
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Users.SingleOrDefaultAsync(x => x.UserId == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task SaveUserAsync(User p)
        {
            try
            {
                await using var context = new TraTieShopContext();
                p.UserId = context.Users.Max(x => x.UserId) + 1;
                await context.Users.AddAsync(p);
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateUserAsync(User p)
        {
            try
            {
                await using var context = new TraTieShopContext();
                context.Entry(p).State = EntityState.Modified;
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task ChangePasswordAsync(ChangePasswordRequest request)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var user = await context.Users.SingleOrDefaultAsync(c => c.UserId == request.UserId);
                if (user != null)
                {
                    user.PassWord = request.NewPassword;
                    context.Users.Update(user);
                    await context.SaveChangesAsync();
                }
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task DeleteUserAsync(int id)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var user = await context.Users.SingleOrDefaultAsync(c => c.UserId == id);

                if (user != null)
                {
                    context.Users.Remove(user);
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<TokenViewModel> Login(LoginRequest request)
        {
            await using var context = new TraTieShopContext();

            var account = await context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.UserName == request.UserName); 

            if (account == null)
            {
                throw new ArgumentException("UserName does not exist.");
            }

            // Giải mã hoặc kiểm tra mật khẩu
            if (account.PassWord != request.PassWord) 
            {
                throw new ArgumentException("Incorrect password");
            }

            var accountViewModel = new UserViewModel
            {
                UserId = account.UserId,
                FullName = account.FullName,
                Address = account.Address,
                Phone = account.Phone,
                Gender = account.Gender,
                Email = account.Email,
                UserName = account.UserName,
                PassWord = account.PassWord,
                RoleId = account.RoleId,
                Status = account.Status,
                RoleName = account.Role.RoleName
            };

            return new TokenViewModel
            {
                UserProfile = accountViewModel // Đúng đối tượng
            };
        }
    }
}
