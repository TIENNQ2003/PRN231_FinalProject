using AutoMapper;
using BusinessObject.DTO.Order;
using BusinessObject.Models;
using DataAccess.DAO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.Orders;

namespace TratieShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly IOrderRepository _repository = new OrderRepository();

        public OrdersController(IMapper mapper)
        {
            _mapper = mapper;
        }
        [HttpGet("statistics/month")]
        [Authorize]
        public async Task<ActionResult<StatisticInMonth>> GetStatisticInMonth()
        {
            var result = await _repository.StatisticInMonth();
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// API lấy thống kê chung theo khoảng thời gian.
        /// </summary>
        [HttpGet("statistics/general")]
        [Authorize]
        public async Task<ActionResult<StatisticGeneral>> GetStatisticGeneral([FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo)
        {
            var result = await _repository.StatisticGeneral(dateFrom, dateTo);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _repository.GetOrdersAsync();
            return Ok(orders);
        }
       
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<Order>> GetOrderByOrderId(int id)
        {
            var order = await _repository.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
        [HttpGet("GetUserOrders/{userId}")]
        public async Task<ActionResult<OrderViewModel>> GetOrderByUserId(int userId)
        {
            var order = await _repository.GetOrderByUserIdAsync(userId);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostOrder(CreateOrderRequest request)
        {
            var createOrder = _mapper.Map<Order>(request);
            await _repository.SaveOrderAsync(createOrder);
            return NoContent();
        }
        [HttpPost("CreateOrderByNow")]
        [Authorize]
        public async Task<IActionResult> CreateOrderByNow(CreateOrderRequest request)
        {

            var createOrder = _mapper.Map<Order>(request);
            await _repository.SaveOrderByNowAsync(createOrder);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _repository.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            await _repository.DeleteOrderAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateOrder(int id, UpdateOrderRequest request)
        {
            var existingOrder = await _repository.GetOrderByIdAsync(id);
            if (existingOrder == null) return NotFound();

            var updateOrder = _mapper.Map<Order>(request);
            await _repository.UpdateOrderAsync(updateOrder);
            return NoContent();
        }
    }
}
