using BusinessObject.DTO.Category;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class CategoryDAO
    {
        public static async Task<List<CategoryViewModel>> GetCategoriesAsync()
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Categories.Include(x=>x.Products).Where(x=>x.IsDeleted==false)
                    .Select(x => new CategoryViewModel
                    {
                        CategoryId = x.CategoryId,
                        CategoryName = x.CategoryName,
                        Status = x.Status,
                        IsDeleted = x.IsDeleted,
                        ProductCount = x.Products.Count()
                    }).ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<Category?> FindCategoryByIdAsync(int id)
        {
            try
            {
                await using var context = new TraTieShopContext();
                return await context.Categories.SingleOrDefaultAsync(x => x.CategoryId == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task SaveCategoryAsync(Category p)
        {
            try
            {
                await using var context = new TraTieShopContext();
                p.CategoryId = context.Categories.Max(x => x.CategoryId) + 1;
                await context.Categories.AddAsync(p);
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateCategoryAsync(Category p)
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

        public static async Task DeleteCategoryAsync(int id)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var Category = await context.Categories.SingleOrDefaultAsync(c => c.CategoryId == id);

                if (Category != null)
                {
                    Category.IsDeleted = true;
                    context.Categories.Update(Category);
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
