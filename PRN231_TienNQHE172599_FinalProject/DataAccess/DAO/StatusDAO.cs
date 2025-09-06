using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class StatusDAO
    {
        public static async Task<List<Status>> GetStatusesAsync()
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Statuses.ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<Status?> FindStatusByIdAsync(int id)
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Statuses.SingleOrDefaultAsync(x => x.StatusId == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task SaveStatusAsync(Status p)
        {
            try
            {
                await using var context = new TraTieShopContext();
                p.StatusId = context.Statuses.Max(x => x.StatusId) + 1;
                await context.Statuses.AddAsync(p);
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateStatusAsync(Status p)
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

        public static async Task DeleteStatusAsync(int id)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var Status = await context.Statuses.SingleOrDefaultAsync(c => c.StatusId == id);

                if (Status != null)
                {
                    context.Statuses.Remove(Status);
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
