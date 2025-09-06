using BusinessObject.DTO.Product;
using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Products
{
    public interface IProductRepository
    {
        Task<int> SaveProductAsync(Product p);
        Task<ProductViewModelById?> GetProductByIdAsync(int id);
        Task DeleteProductAsync(int id);
        Task UpdateProductAsync(Product p);
        Task<List<ProductViewModel>> GetProductsAsync();
        Task<List<ProductViewModel>> GetRelatedProducts(int ProId);
        Task<List<ProductViewModel>> GetNewestProduct();
        Task<List<ProductViewModel>> GetSaleProduct();
    }
}
