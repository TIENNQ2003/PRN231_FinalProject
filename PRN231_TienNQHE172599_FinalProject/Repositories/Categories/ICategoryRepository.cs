using BusinessObject.DTO.Category;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Categories
{
    public interface ICategoryRepository
    {
        Task SaveCategoryAsync(Category p);
        Task<Category?> GetCategoryByIdAsync(int id);
        Task DeleteCategoryAsync(int id);
        Task UpdateCategoryAsync(Category p);
        Task<List<CategoryViewModel>> GetCategoriesAsync();
    }
}
