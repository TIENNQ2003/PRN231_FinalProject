using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class RoleDAO
    {
        public static async Task<List<Role>> GetRolesAsync()
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Roles.Where(x=>x.IsDeleted==false).ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<Role?> FindRoleByIdAsync(int id)
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Roles.SingleOrDefaultAsync(x => x.RoleId == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task SaveRoleAsync(Role p)
        {
            try
            {
                await using var context = new TraTieShopContext();
                p.RoleId = context.Roles.Max(x => x.RoleId) + 1;
                await context.Roles.AddAsync(p);
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateRoleAsync(Role p)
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

        public static async Task DeleteRoleAsync(int id)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var Role = await context.Roles.SingleOrDefaultAsync(c => c.RoleId == id);

                if (Role != null)
                {
                    Role.IsDeleted = true;
                    context.Roles.Update(Role);
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
