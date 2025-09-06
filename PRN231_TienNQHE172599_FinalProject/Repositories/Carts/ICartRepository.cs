using BusinessObject.DTO.Cart;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Carts
{
    public interface ICartRepository
    {
        Task SaveCartAsync(Cart p);
        Task<List<CartViewModel>> GetCartByUserIdAsync(int Uid);
        Task DeleteCartAsync(int cartId);
        Task UpdateCartAsync(Cart p);
        Task<Cart?> FindCartByIdAsync(int cartId);
    }
}
