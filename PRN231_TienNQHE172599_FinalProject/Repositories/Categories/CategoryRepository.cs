using BusinessObject.DTO.Category;
using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Categories
{
    public class CategoryRepository : ICategoryRepository
    {
        public async Task DeleteCategoryAsync(int id) => await CategoryDAO.DeleteCategoryAsync(id);
        public async Task SaveCategoryAsync(Category p) => await CategoryDAO.SaveCategoryAsync(p);
        public async Task UpdateCategoryAsync(Category p) => await CategoryDAO.UpdateCategoryAsync(p);
        public async Task<List<CategoryViewModel>> GetCategoriesAsync() => await CategoryDAO.GetCategoriesAsync();
        public async Task<Category?> GetCategoryByIdAsync(int id) => await CategoryDAO.FindCategoryByIdAsync(id);
    }
}
