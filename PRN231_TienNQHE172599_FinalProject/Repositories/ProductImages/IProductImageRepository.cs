using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.ProductImages
{
    public interface IProductImageRepository
    {
        Task SaveProductImageAsync(ProductImage p);
        Task<List<ProductImage>> GetProductImageByProIdAsync(int Proid);
        Task DeleteProductImageAsync(int ProductImageId);
        Task UpdateProductImageAsync(ProductImage p);
        Task<ProductImage?> FindProductImageByIdAsync(int ProductImageId);
    }
}
