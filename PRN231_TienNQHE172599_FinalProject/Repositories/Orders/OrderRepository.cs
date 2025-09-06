using BusinessObject.DTO.Order;
using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Orders
{
    public class OrderRepository :IOrderRepository
    {
        public async Task DeleteOrderAsync(int id) => await OrderDAO.DeleteOrderAsync(id);
        public async Task SaveOrderAsync(Order p) => await OrderDAO.SaveOrderAsync(p);
        public async Task SaveOrderByNowAsync(Order p) => await OrderDAO.SaveOrderByNowAsync(p);
        public async Task UpdateOrderAsync(Order p) => await OrderDAO.UpdateOrderAsync(p);
        public async Task<List<OrderViewModel>> GetOrdersAsync()
        {
            return await OrderDAO.GetOrdersAsync();
        }
        public async Task<OrderViewModel?> GetOrderByIdAsync(int id) => await OrderDAO.FindOrderByIdAsync(id);
        public async Task<StatisticInMonth?> StatisticInMonth() => await OrderDAO.StatisticInMonth();
        public async Task<StatisticGeneral?> StatisticGeneral(DateTime? dateFrom, DateTime? dateTo) => await OrderDAO.StatisticGeneral(dateFrom,dateTo);
        public async Task<List<OrderViewModel>> GetOrderByUserIdAsync(int id) => await OrderDAO.GetOrderByUserIdAsync(id);
        

        public async Task<List<OrderDetail>> GetOrderDetailsByOderIdAsync(int Uid) => await OrderDetailDAO.GetOrderDetailByOrderIdAsync(Uid);
    }
}
