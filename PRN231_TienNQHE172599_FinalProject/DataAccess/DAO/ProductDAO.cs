using BusinessObject.DTO.Category;
using BusinessObject.DTO.Product;
using BusinessObject.DTO.ProductImage;
using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DataAccess.DAO
{
    public class ProductDAO
    {
        //public static async Task<List<Product>> GetProductsAsync(decimal? priceFrom, decimal? priceTo, string? productName)
        public static async Task<List<ProductViewModel>> GetProductsAsync()
        {
            try
            {
                await using var context = new TraTieShopContext();

                // Sử dụng AsNoTracking để không theo dõi các thay đổi, giúp giảm tải và tránh DataReader mở quá lâu
                var products = await context.Products.Include(x=>x.Category)
                                             .Include(p => p.ProductImages).Where(p => p.IsDeleted==false)  // Bao gồm các hình ảnh sản phẩm
                                             .Select(x => new ProductViewModel
                                             {
                                                 ProductId = x.ProductId,
                                                 ProductName = x.ProductName,
                                                 CategoryId = x.CategoryId,
                                                 Description = x.Description,
                                                 UnitPrice = x.UnitPrice,
                                                 UnitinStock = x.UnitinStock,
                                                 Discount = x.Discount,
                                                 Status = x.Status,
                                                 IsDeleted = x.IsDeleted,
                                                 ImportPrice = x.ImportPrice,
                                                 ImportPriceShow = x.ImportPriceShow,
                                                 DateImport = x.DateImport,
                                                 QuantityImport = x.QuantityImport,
                                                 CategoryName = x.Category.CategoryName,
                                                 ProductImages = x.ProductImages.FirstOrDefault() != null
                                                     ? new ProductImageViewModel
                                                     {
                                                         ImageId = x.ProductImages.FirstOrDefault().ImageId,
                                                         ProductId = x.ProductImages.FirstOrDefault().ProductId,
                                                         DefaultImage =(bool) x.ProductImages.FirstOrDefault().DefaultImage,
                                                         ImageUrl = x.ProductImages.FirstOrDefault().ImageUrl
                                                     }
                                                     : null  
                                             })
                                             .ToListAsync();  

                return products;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task<List<ProductViewModel>> GetRelatedProductsAsync(int ProId)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var product = await context.Products.FirstOrDefaultAsync(x => x.ProductId == ProId);
                if(product != null)
                {
                    // Sử dụng AsNoTracking để không theo dõi các thay đổi, giúp giảm tải và tránh DataReader mở quá lâu
                    var products = await context.Products.Include(x => x.Category)
                                                 .Include(p => p.ProductImages).Where(p => p.IsDeleted == false)  // Bao gồm các hình ảnh sản phẩm
                                                 .Select(x => new ProductViewModel
                                                 {
                                                     ProductId = x.ProductId,
                                                     ProductName = x.ProductName,
                                                     CategoryId = x.CategoryId,
                                                     Description = x.Description,
                                                     UnitPrice = x.UnitPrice,
                                                     UnitinStock = x.UnitinStock,
                                                     Discount = x.Discount,
                                                     Status = x.Status,
                                                     IsDeleted = x.IsDeleted,
                                                     ImportPrice = x.ImportPrice,
                                                     ImportPriceShow = x.ImportPriceShow,
                                                     DateImport = x.DateImport,
                                                     QuantityImport = x.QuantityImport,
                                                     CategoryName = x.Category.CategoryName,
                                                     ProductImages = x.ProductImages.FirstOrDefault() != null
                                                         ? new ProductImageViewModel
                                                         {
                                                             ImageId = x.ProductImages.FirstOrDefault().ImageId,
                                                             ProductId = x.ProductImages.FirstOrDefault().ProductId,
                                                             DefaultImage = (bool)x.ProductImages.FirstOrDefault().DefaultImage,
                                                             ImageUrl = x.ProductImages.FirstOrDefault().ImageUrl
                                                         }
                                                         : null
                                                 }).Where(p => p.CategoryId == product.CategoryId && p.ProductId != product.ProductId)
                                                 .Take(4)
                                                 .ToListAsync();
                    return products;
                }
                return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task<List<ProductViewModel>> GetSaleProductsAsync()
        {
            try
            {
                await using var context = new TraTieShopContext();

                // Sử dụng AsNoTracking để không theo dõi các thay đổi, giúp giảm tải và tránh DataReader mở quá lâu
                var products = await context.Products.Include(x => x.Category)
                                             .Include(p => p.ProductImages).Where(p => p.IsDeleted == false)  // Bao gồm các hình ảnh sản phẩm
                                             .Select(x => new ProductViewModel
                                             {
                                                 ProductId = x.ProductId,
                                                 ProductName = x.ProductName,
                                                 CategoryId = x.CategoryId,
                                                 Description = x.Description,
                                                 UnitPrice = x.UnitPrice,
                                                 UnitinStock = x.UnitinStock,
                                                 Discount = x.Discount,
                                                 Status = x.Status,
                                                 IsDeleted = x.IsDeleted,
                                                 ImportPrice = x.ImportPrice,
                                                 ImportPriceShow = x.ImportPriceShow,
                                                 DateImport = x.DateImport,
                                                 QuantityImport = x.QuantityImport,
                                                 CategoryName = x.Category.CategoryName,
                                                 ProductImages = x.ProductImages.FirstOrDefault() != null
                                                     ? new ProductImageViewModel
                                                     {
                                                         ImageId = x.ProductImages.FirstOrDefault().ImageId,
                                                         ProductId = x.ProductImages.FirstOrDefault().ProductId,
                                                         DefaultImage = (bool)x.ProductImages.FirstOrDefault().DefaultImage,
                                                         ImageUrl = x.ProductImages.FirstOrDefault().ImageUrl
                                                     }
                                                     : null
                                             }).OrderByDescending(p => p.Discount).Take(4)
                                             .ToListAsync();

                return products;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public static async Task<List<ProductViewModel>> GetNewestProductsAsync()
        {
            try
            {
                await using var context = new TraTieShopContext();

                // Sử dụng AsNoTracking để không theo dõi các thay đổi, giúp giảm tải và tránh DataReader mở quá lâu
                var products = await context.Products.Include(x => x.Category)
                                             .Include(p => p.ProductImages).Where(p => p.IsDeleted == false)  // Bao gồm các hình ảnh sản phẩm
                                             .Select(x => new ProductViewModel
                                             {
                                                 ProductId = x.ProductId,
                                                 ProductName = x.ProductName,
                                                 CategoryId = x.CategoryId,
                                                 Description = x.Description,
                                                 UnitPrice = x.UnitPrice,
                                                 UnitinStock = x.UnitinStock,
                                                 Discount = x.Discount,
                                                 Status = x.Status,
                                                 IsDeleted = x.IsDeleted,
                                                 ImportPrice = x.ImportPrice,
                                                 ImportPriceShow = x.ImportPriceShow,
                                                 DateImport = x.DateImport,
                                                 QuantityImport = x.QuantityImport,
                                                 CategoryName = x.Category.CategoryName,
                                                 ProductImages = x.ProductImages.FirstOrDefault() != null
                                                     ? new ProductImageViewModel
                                                     {
                                                         ImageId = x.ProductImages.FirstOrDefault().ImageId,
                                                         ProductId = x.ProductImages.FirstOrDefault().ProductId,
                                                         DefaultImage = (bool)x.ProductImages.FirstOrDefault().DefaultImage,
                                                         ImageUrl = x.ProductImages.FirstOrDefault().ImageUrl
                                                     }
                                                     : null
                                             }).OrderBy(p => p.ProductId).Take(4)
                                             .ToListAsync();

                return products;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }


        public static async Task<ProductViewModelById?> FindProductByIdAsync(int prodId)
        {
            try
            {
                await using var context = new TraTieShopContext();

                // Fetch the product by its id
                var product = await context.Products
                                           .Include(p => p.Category)    // Include Category to fetch its details
                                           .Include(p => p.ProductImages)  // Include ProductImages to fetch images related to the product
                                           .SingleOrDefaultAsync(x => x.ProductId == prodId);

                if (product == null)
                {
                    return null;  // If the product is not found, return null
                }

                // Map the product to ProductViewModel
                return new ProductViewModelById
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName ?? string.Empty,  // Nếu null, gán chuỗi rỗng
                    CategoryId = product.CategoryId ?? 0,  // Nếu null, gán 0
                    Description = product.Description ?? string.Empty,
                    UnitPrice = product.UnitPrice ?? 0m,  // Nếu null, gán 0m (decimal)
                    UnitinStock = product.UnitinStock ?? 0,
                    Discount = product.Discount ?? 0,
                    Status = product.Status ?? false,
                    IsDeleted = product.IsDeleted ?? false,
                    ImportPrice = product.ImportPrice ?? 0m,
                    ImportPriceShow = product.ImportPriceShow ?? 0,
                    DateImport = product.DateImport ?? DateTime.MinValue,  // Nếu null, gán ngày mặc định
                    QuantityImport = product.QuantityImport ?? 0,
                    CategoryName = product.Category?.CategoryName ?? "Unknown",  // Nếu null, gán "Unknown"

                    ProductImages = product.ProductImages?.Select(m => new ProductImageViewModel
                    {
                        ImageId = m.ImageId,
                        ProductId = m.ProductId,
                        DefaultImage = m.DefaultImage ?? false,  // Nếu null, gán false
                        ImageUrl = m.ImageUrl ?? string.Empty
                    }).ToList() ?? new List<ProductImageViewModel>()  // Nếu null, gán danh sách rỗng
                };
            }
            catch (Exception e)
            {
                throw new Exception("An error occurred while retrieving the product: " + e.Message);
            }
        }

        public static async Task<int> SaveProductAsync(Product p)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var productId = context.Products.Max(x => x.ProductId);
                p.ProductId = productId+1;

                var productImagesList = p.ProductImages.ToList();

                for (int i = 0; i < productImagesList.Count; i++)
                {
                    if (i == 0)
                    {
                        productImagesList[i].DefaultImage = true;
                    }
                    else
                    {
                        productImagesList[i].DefaultImage = false;
                    }
                    productImagesList[i].ImageUrl = "Images\\Product\\" + p.ProductId + "\\" + productImagesList[i].ImageUrl;
                }
                p.ProductImages = productImagesList;
               await context.Products.AddAsync(p);
                await context.SaveChangesAsync();
                //var maxImageId = context.ProductImages.Max(x => x.ImageId);

                

                //// Add all images at once
                //await context.ProductImages.AddRangeAsync(p.ProductImages);
                //await context.SaveChangesAsync();
                return p.ProductId;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateProductAsync(Product p)
        {
            try
            {
                await using var context = new TraTieShopContext();
                context.Entry(p).State = EntityState.Modified;
                // Lấy danh sách tất cả ảnh cần cập nhật trước
                var productImageIds = p.ProductImages.Select(img => img.ImageId).ToList();
                var imagesToUpdate = await context.ProductImages
                                                 .Where(img => productImageIds.Contains(img.ImageId))
                                                 .ToListAsync();

                // Cập nhật đường dẫn ảnh cho danh sách này
                foreach (var image in imagesToUpdate)
                {
                    var updatedImage = p.ProductImages.FirstOrDefault(img => img.ImageId == image.ImageId);
                    if (updatedImage != null)
                    {
                        image.ImageUrl = $"Images\\Product\\{p.ProductId}\\{updatedImage.ImageUrl}";
                    }
                }

                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task DeleteProductAsync(int productId)
        {
            try
            {
                await using var context = new TraTieShopContext();
                var product = await context.Products.SingleOrDefaultAsync(c => c.ProductId == productId);

                if (product != null)
                {
                    product.IsDeleted = true;
                    context.Products.Update(product);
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
