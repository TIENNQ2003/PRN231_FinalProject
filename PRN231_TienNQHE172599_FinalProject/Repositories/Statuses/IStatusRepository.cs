using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Statuses
{
    public interface IStatusRepository
    {
        Task<List<Status>> GetStatusesAsync();
    }
}
