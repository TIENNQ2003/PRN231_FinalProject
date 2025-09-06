using BusinessObject.DTO.Cart;
using BusinessObject.DTO.ProductImage;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class CartDAO
    {
        public static async Task<List<CartViewModel>> GetCartByUserIdAsync(int uId)
        {
            var listCarts = new List<CartViewModel>();
            try
            {
                using (var context = new TraTieShopContext())
                {
                    listCarts = await context.Carts.Include(x => x.Product).ThenInclude(pro => pro.ProductImages)
                        .Where(o => o.UserId == uId).Select(x=>new CartViewModel
                        {
                            CartId = x.CartId,  
                            ProductId=x.ProductId,
                            Quantity=x.Quantity,
                            Price=x.Price,
                            Product= new BusinessObject.DTO.Product.ProductViewModel
                            {
                                ProductName=x.Product.ProductName,
                                UnitPrice=x.Product.UnitPrice,
                                UnitinStock=x.Product.UnitinStock,
                                Discount=x.Product.Discount,
                                ProductImages = x.Product.ProductImages.FirstOrDefault(pi => pi.DefaultImage == true) != null
                                                         ? new ProductImageViewModel
                                                         {
                                                             ImageId = x.Product.ProductImages.FirstOrDefault(pi => pi.DefaultImage == true).ImageId,
                                                             ProductId = x.Product.ProductImages.FirstOrDefault(pi => pi.DefaultImage == true).ProductId,
                                                             ImageUrl = x.Product.ProductImages.FirstOrDefault(pi => pi.DefaultImage == true).ImageUrl
                                                         }
                                                         : null
                            }
                        })
                        .ToListAsync(); // Sử dụng ToListAsync thay vì ToList để bất đồng bộ
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return listCarts;
        }
        public static async Task<Cart?> FindCartByIdAsync(int cartId)
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Carts.SingleOrDefaultAsync(x => x.CartId == cartId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task SaveCartAsync(Cart p)
        {
            try
            {
                using (var context = new TraTieShopContext())
                {
                    var cartcheck = await context.Carts.FirstOrDefaultAsync(x => x.ProductId == p.ProductId && x.UserId == p.UserId);
                    if (cartcheck != null)
                    {
                        cartcheck.Quantity = cartcheck.Quantity + p.Quantity;
                        context.Carts.Update(cartcheck);
                        await context.SaveChangesAsync();
                        return;
                    }
                    p.DateInsert = DateTime.Now;
                    await context.Carts.AddAsync(p); // Dùng AddAsync để thêm bất đồng bộ
                    await context.SaveChangesAsync(); // Dùng SaveChangesAsync để lưu thay đổi bất đồng bộ
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateCartAsync(Cart p)
        {
            try
            {
                using (var context = new TraTieShopContext())
                {
                    context.Entry(p).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    await context.SaveChangesAsync(); // Dùng SaveChangesAsync để lưu thay đổi bất đồng bộ
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task DeleteCartAsync(int cartId)
        {
            try
            {
                using (var context = new TraTieShopContext())
                {
                    var CartToDelete = await context.Carts
                        .SingleOrDefaultAsync(c => c.CartId == cartId); // Dùng SingleOrDefaultAsync

                    if (CartToDelete != null)
                    {
                        context.Carts.Remove(CartToDelete);
                        await context.SaveChangesAsync(); // Dùng SaveChangesAsync để lưu thay đổi bất đồng bộ
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
