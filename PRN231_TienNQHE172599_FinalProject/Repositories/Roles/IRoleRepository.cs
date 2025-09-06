using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Roles
{
    public interface IRoleRepository
    {
        Task SaveRoleAsync(Role p);
        Task<Role?> GetRoleByIdAsync(int id);
        Task DeleteRoleAsync(int id);
        Task UpdateRoleAsync(Role p);
        Task<List<Role>> GetRolesAsync();
    }
}
