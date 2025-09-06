using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Roles
{
    public class RoleRepository : IRoleRepository
    {
        public async Task DeleteRoleAsync(int id) => await RoleDAO.DeleteRoleAsync(id);
        public async Task SaveRoleAsync(Role p) => await RoleDAO.SaveRoleAsync(p);
        public async Task UpdateRoleAsync(Role p) => await RoleDAO.UpdateRoleAsync(p);
        public async Task<List<Role>> GetRolesAsync() => await RoleDAO.GetRolesAsync();
        public async Task<Role?> GetRoleByIdAsync(int id) => await RoleDAO.FindRoleByIdAsync(id);
    }
}
