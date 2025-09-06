using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class ProductImageDAO
    {
        public static async Task<List<ProductImage>> GetProductImageByProIdAsync(int ProId)
        {
            var listProductImages = new List<ProductImage>();
            try
            {
                using (var context = new TraTieShopContext())
                {
                    listProductImages = await context.ProductImages
                        .Where(o => o.ProductId == ProId)
                        .ToListAsync(); // Sử dụng ToListAsync thay vì ToList để bất đồng bộ
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return listProductImages;
        }
        public static async Task<ProductImage?> FindProductImageByIdAsync(int ProductImageId)
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.ProductImages.SingleOrDefaultAsync(x => x.ImageId == ProductImageId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task SaveProductImageAsync(ProductImage p)
        {
            try
            {
                using (var context = new TraTieShopContext())
                {
                    await context.ProductImages.AddAsync(p); // Dùng AddAsync để thêm bất đồng bộ
                    await context.SaveChangesAsync(); // Dùng SaveChangesAsync để lưu thay đổi bất đồng bộ
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateProductImageAsync(ProductImage p)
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

        public static async Task DeleteProductImageAsync(int ProductImageId)
        {
            try
            {
                using (var context = new TraTieShopContext())
                {
                    var ProductImageToDelete = await context.ProductImages
                        .SingleOrDefaultAsync(c => c.ImageId == ProductImageId); // Dùng SingleOrDefaultAsync

                    if (ProductImageToDelete != null)
                    {
                        context.ProductImages.Remove(ProductImageToDelete);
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
