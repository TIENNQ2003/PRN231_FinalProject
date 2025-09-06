using AutoMapper;
using BusinessObject.DTO.Cart;
using BusinessObject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.Carts;

namespace TratieShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly ICartRepository _repository = new CartRepository();

        public CartsController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<CartViewModel>>> GetCarts([FromQuery] int userId)
        {
            var Carts = await _repository.GetCartByUserIdAsync(userId);
            return Ok(Carts);
        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostCart(CreateCartRequest request)
        {
            var createCart = _mapper.Map<Cart>(request);
            await _repository.SaveCartAsync(createCart);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteCart(int id)
        {
            var Cart = await _repository.FindCartByIdAsync(id);
            if (Cart == null) return NotFound();
            await _repository.DeleteCartAsync(id);
            return NoContent();
        }

        [HttpPut("{cartId}")]
        [Authorize]
        public async Task<IActionResult> UpdateCart(int cartId, [FromBody] UpdateCartRequest request)
        {
            var existingCart = await _repository.FindCartByIdAsync(cartId);
            if (existingCart == null) return NotFound();

            existingCart.Quantity = request.Quantity; 
            existingCart.Price = request.Price;

            await _repository.UpdateCartAsync(existingCart);
            return NoContent();
        }
    }
}
