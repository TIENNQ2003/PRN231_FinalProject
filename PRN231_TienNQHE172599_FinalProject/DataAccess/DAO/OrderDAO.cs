using BusinessObject.DTO.Order;
using BusinessObject.DTO.OrderDetail;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class OrderDAO
    {
        //public static async Task<List<Order>> GetOrdersAsync(DateTime? startDate, DateTime? endDate)
        public static async Task<List<OrderViewModel>> GetOrdersAsync()
        {
            try
            {
                await using var context = new TraTieShopContext();

                var query = context.Orders.Where(o => o.IsDeleted == false).Include(x => x.Status).Include(x => x.User).Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    TotalPrice = o.TotalPrice,
                    StatusId = o.StatusId,
                    StatusName = o.Status.StatusName
                }).AsQueryable();

                // Chỉ lọc theo ngày nếu startDate hoặc endDate có giá trị
                //if (startDate.HasValue)
                //{
                //    query = query.Where(o => o.OrderDate >= startDate.Value);
                //}

                //if (endDate.HasValue)
                //{
                //    query = query.Where(o => o.OrderDate <= endDate.Value);
                //}

                // Trả về danh sách đơn hàng đầy đủ
                return await query
                    .OrderByDescending(o => o.OrderId)
                    .ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception("Error fetching orders: " + e.Message);
            }
        }

        public static async Task<List<OrderViewModel>> GetOrderByUserIdAsync(int userID)
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Orders.Include(x => x.Status).Where(o => o.UserId == userID).Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    TotalPrice = o.TotalPrice,
                    StatusName = o.Status.StatusName,
                    DeliverAddress = o.DeliverAddress,
                    StatusId = o.Status.StatusId,
                }).OrderByDescending(o => o.OrderId).ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<OrderViewModel?> FindOrderByIdAsync(int orderId)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var order = await context.Orders.Include(x => x.User)
                .Include(o => o.Status)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .ThenInclude(p => p.ProductImages)
                .SingleOrDefaultAsync(x => x.OrderId == orderId);

                if (order == null) return null;

                return new OrderViewModel
                {
                    OrderId = order.OrderId,
                    UserId = order.UserId,
                    OrderDate = order.OrderDate,
                    RequireDate = order.RequireDate,
                    ShippedDate = order.ShippedDate,
                    StatusId = order.StatusId,
                    DeliverAddress = order.DeliverAddress,
                    Phone = order.Phone,
                    ReceiverName = order.ReceiverName,
                    TotalPrice = order.TotalPrice,
                    StatusName = order.Status?.StatusName,
                    FullName = order.User.FullName,
                    EmailUser = order.User.Email,
                    PhoneUser = order.User.Phone,
                    AddressUser = order.User.Address,
                    OrderDetails = order.OrderDetails.Select(od => new OrderDetailViewModel
                    {
                        OrderId = od.OrderId,
                        ProductId = od.ProductId,
                        ProductName = od.Product.ProductName,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        ImageName = od.Product.ProductImages.FirstOrDefault(pm => pm.DefaultImage == true)?.ImageUrl
                    }).ToList()
                };
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task<StatisticInMonth?> StatisticInMonth()
        {
            try
            {
                await using var context = new TraTieShopContext();
                var order = context.Orders
                .Include(o => o.Status).Where(o => o.IsDeleted == false && o.OrderDate.HasValue && o.OrderDate.Value.Month == DateTime.Now.Month && o.OrderDate.Value.Year == DateTime.Now.Year).AsQueryable();

                if (order == null) return null;

                return new StatisticInMonth
                {
                    TotalRevenue = order.Where(o => o.StatusId == 2).Sum(o => o.TotalPrice),
                    TotalOrder = order.Count(),
                    TotalSuccessOrder = order.Where(o => o.StatusId == 2).Count(),
                    TotalCancelOrder = order.Where(o => o.StatusId == 3).Count(),
                };
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task<StatisticGeneral?> StatisticGeneral(DateTime? dateFrom, DateTime? dateTo)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var orderDefault = context.Orders.Include(o => o.Status).AsQueryable();
                if (dateFrom == null && dateTo == null)
                {
                    orderDefault = orderDefault.Where(o => o.IsDeleted == false && o.OrderDate.HasValue && o.OrderDate.Value.Month == DateTime.Now.Month && o.OrderDate.Value.Year == DateTime.Now.Year).AsQueryable();
                }
                if (dateFrom != null)
                {
                    orderDefault = orderDefault.Where(x => x.OrderDate >= dateFrom);
                }
                if (dateTo != null)
                {
                    orderDefault = orderDefault.Where(x => x.OrderDate <= dateTo);
                }
                var allStatuses = await context.Statuses
            .Select(s => new { s.StatusId, s.StatusName })
            .ToListAsync();
                return new StatisticGeneral
                {
                    OrderAndNumberOfOrders = allStatuses
                   .GroupJoin(
                orderDefault,
                status => status.StatusId,
                order => order.StatusId,
                (status, orders) => new OrderAndNumberOfOrder
                {
                    TypeOfOrder = status.StatusName,
                    NumberOfOrder = orders.Count()
                }
                )
                 .ToList(),
                    DailyRevenues = orderDefault.Where(x => x.StatusId == 2)
                   .GroupBy(o => o.OrderDate) // Kiểm tra null
                   .Select(g => new DailyRevenue // Sử dụng model thay vì anonymous type
                   {
                       Date = g.Key,
                       TotalRevenue = g.Sum(x => x.TotalPrice)
                   })
                    .ToList()
                };
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task SaveOrderAsync(Order p)
        {
            //try
            //{
            await using var context = new TraTieShopContext();
            p.OrderId = context.Orders.Max(x => x.OrderId) + 1;
            p.OrderDate = DateTime.Now;
            await context.Orders.AddAsync(p);
            await context.SaveChangesAsync();

            int orderId = p.OrderId;
            foreach (var orderDetail in p.OrderDetails)
            {
                orderDetail.OrderId = orderId;

                var existingDetail = await context.OrderDetails
                    .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == orderDetail.ProductId);
                var product = await context.Products
                    .FirstOrDefaultAsync(od =>od.ProductId == orderDetail.ProductId);
                if(product != null)
                {
                    product.UnitinStock = product.UnitinStock - orderDetail.Quantity;
                    context.Products.Update(product);
                }
                if (existingDetail == null)
                {
                    await context.OrderDetails.AddAsync(orderDetail);
                }
            }
            var listcart = context.Carts.Where(x => x.UserId == p.UserId).ToList();
            context.Carts.RemoveRange(listcart);
            await context.SaveChangesAsync();
            //}
            //catch (Exception e)
            //{
            //    throw new Exception("Error: " + e.InnerException?.Message ?? e.Message);
            //}
        }
        public static async Task SaveOrderByNowAsync(Order p)
        {
            //try
            //{
            await using var context = new TraTieShopContext();
            p.OrderId = context.Orders.Max(x => x.OrderId) + 1;
            p.OrderDate = DateTime.Now;
            await context.Orders.AddAsync(p);
            await context.SaveChangesAsync();

            int orderId = p.OrderId;
            foreach (var orderDetail in p.OrderDetails)
            {
                orderDetail.OrderId = orderId;

                var existingDetail = await context.OrderDetails
                    .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == orderDetail.ProductId);
                var product = await context.Products
                   .FirstOrDefaultAsync(od => od.ProductId == orderDetail.ProductId);
                if (product != null)
                {
                    product.UnitinStock = product.UnitinStock - orderDetail.Quantity;
                    context.Products.Update(product);
                }
                if (existingDetail == null)
                {
                    await context.OrderDetails.AddAsync(orderDetail);
                }
            }

            await context.SaveChangesAsync();
            //}
            //catch (Exception e)
            //{
            //    throw new Exception("Error: " + e.InnerException?.Message ?? e.Message);
            //}
        }

        public static async Task UpdateOrderAsync(Order p)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var order = await context.Orders.SingleOrDefaultAsync(c => c.OrderId == p.OrderId);
                if (order != null)
                {
                    order.StatusId = p.StatusId;
                    if (p.StatusId == 1)
                    {
                        order.RequireDate = DateTime.Now;
                    }
                    if (p.StatusId == 2)
                    {
                        order.ShippedDate = DateTime.Now;
                    }
                    if(p.StatusId == 3)
                    {
                        foreach (var orderDetail in p.OrderDetails)
                        {
                            var product = await context.Products
                     .FirstOrDefaultAsync(od => od.ProductId == orderDetail.ProductId);
                            if (product != null)
                            {
                                product.UnitinStock = product.UnitinStock + orderDetail.Quantity;
                                context.Products.Update(product);
                            }
                        }

                    }
                    context.Orders.Update(order);
                    await context.SaveChangesAsync();
                }

            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task DeleteOrderAsync(int orderId)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var order = await context.Orders.SingleOrDefaultAsync(c => c.OrderId == orderId);

                if (order != null)
                {
                    order.IsDeleted = true;
                    context.Orders.Update(order);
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
