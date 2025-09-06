using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Statuses
{
    public class StatusRepository : IStatusRepository
    {
        public async Task<List<Status>> GetStatusesAsync() => await StatusDAO.GetStatusesAsync();
    }
}
