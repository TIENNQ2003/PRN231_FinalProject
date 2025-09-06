using BusinessObject.DTO.Product;
using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Products
{
    public class ProductRepository : IProductRepository
    {
        public async Task DeleteProductAsync(int id) => await ProductDAO.DeleteProductAsync(id);
        public async Task<int> SaveProductAsync(Product p) => await ProductDAO.SaveProductAsync(p);
        public async Task UpdateProductAsync(Product p) => await ProductDAO.UpdateProductAsync(p);
        public async Task<List<ProductViewModel>> GetProductsAsync() =>await ProductDAO.GetProductsAsync();
        public async Task<ProductViewModelById?> GetProductByIdAsync(int id) => await ProductDAO.FindProductByIdAsync(id);
        public async Task<List<ProductViewModel>> GetRelatedProducts(int ProId) => await ProductDAO.GetRelatedProductsAsync( ProId);
        public async Task<List<ProductViewModel>> GetNewestProduct() => await ProductDAO.GetNewestProductsAsync();
        public async Task<List<ProductViewModel>> GetSaleProduct() => await ProductDAO.GetSaleProductsAsync();
    }
}
