using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.ProductImages
{
    public class ProductImageRepository : IProductImageRepository
    {
        public Task DeleteProductImageAsync(int ProductImageId) => ProductImageDAO.DeleteProductImageAsync(ProductImageId);

        public Task<ProductImage?> FindProductImageByIdAsync(int ProductImageId) => ProductImageDAO.FindProductImageByIdAsync(ProductImageId);
        public Task<List<ProductImage>> GetProductImageByProIdAsync(int Uid) => ProductImageDAO.GetProductImageByProIdAsync(Uid);

        public Task SaveProductImageAsync(ProductImage p) => ProductImageDAO.SaveProductImageAsync(p);

        public Task UpdateProductImageAsync(ProductImage p) => ProductImageDAO.UpdateProductImageAsync(p);
    }
}
