using BusinessObject.DTO.Cart;
using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Carts
{
    public class CartRepository:ICartRepository
    {
        public Task DeleteCartAsync(int cartId) => CartDAO.DeleteCartAsync(cartId);

        public Task<Cart?> FindCartByIdAsync(int cartId) => CartDAO.FindCartByIdAsync(cartId);
        public Task<List<CartViewModel>> GetCartByUserIdAsync(int Uid) => CartDAO.GetCartByUserIdAsync(Uid);

        public Task SaveCartAsync(Cart p) => CartDAO.SaveCartAsync(p);

        public Task UpdateCartAsync(Cart p) => CartDAO.UpdateCartAsync(p);
    }
}
