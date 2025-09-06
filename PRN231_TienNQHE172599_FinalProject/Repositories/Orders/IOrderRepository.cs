using BusinessObject.DTO.Order;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Orders
{
    public interface IOrderRepository
    {
        Task SaveOrderAsync(Order p);
        Task SaveOrderByNowAsync(Order p);
        Task<OrderViewModel?> GetOrderByIdAsync(int id);
        Task<StatisticGeneral?> StatisticGeneral(DateTime? dateFrom, DateTime? dateTo);
        Task<StatisticInMonth?> StatisticInMonth();
        Task<List<OrderViewModel>> GetOrderByUserIdAsync(int Uid);
        Task DeleteOrderAsync(int id);
        Task UpdateOrderAsync(Order p);
        Task<List<OrderViewModel>> GetOrdersAsync();
        Task<List<OrderDetail>> GetOrderDetailsByOderIdAsync(int Uid);
    }
}
