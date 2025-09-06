using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json;
using TratieShopClient.Models;
using BusinessObject.DTO.Product;
using BusinessObject.Models;
using BusinessObject.DTO.Category; // Đảm bảo bạn đã có model ProductViewModel

namespace TratieShopClient.Controllers
{
    public class ProductManagementController : Controller
    {
        private readonly HttpClient client;
        private string ApiUrl = "https://localhost:7161/api/Products"; // Đảm bảo API URL chính xác
        private readonly IWebHostEnvironment _env;
      
        public ProductManagementController(IWebHostEnvironment env)
        {
            _env = env;
            client = new HttpClient();
            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
        }

        // Action để lấy danh sách sản phẩm và truyền vào View
        public async Task<IActionResult> ProductListAsync()
        {
            try
            {
                // Gọi API để lấy sản phẩm
                HttpResponseMessage response = await client.GetAsync(ApiUrl);

                // Kiểm tra nếu trả về thành công
                if (response.IsSuccessStatusCode)
                {
                    // Đọc dữ liệu JSON từ API
                    string data = await response.Content.ReadAsStringAsync();
                    var products = JsonConvert.DeserializeObject<List<ProductViewModel>>(data);  // Chuyển đổi JSON thành danh sách sản phẩm

                    // Trả về View với danh sách sản phẩm
                    return View(products);
                }
                else
                {
                    // Xử lý nếu không thể lấy dữ liệu từ API
                    return View("Error", new string[] { "Không thể tải dữ liệu từ API." });
                }
            }
            catch (Exception e)
            {
                // Xử lý ngoại lệ nếu có lỗi xảy ra trong quá trình gọi API
                return View("Error", new string[] { e.Message });
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                // Call the API to get product details
                HttpResponseMessage productResponse = await client.GetAsync($"{ApiUrl}/{id}");

                // Call the API to get list of categories
                HttpResponseMessage categoryResponse = await client.GetAsync($"https://localhost:7161/api/categories");

                if (productResponse.IsSuccessStatusCode && categoryResponse.IsSuccessStatusCode)
                {
                    // Read JSON data from API
                    string productData = await productResponse.Content.ReadAsStringAsync();
                    var product = JsonConvert.DeserializeObject<ProductViewModelById>(productData);

                    // Get categories
                    string categoryData = await categoryResponse.Content.ReadAsStringAsync();
                    var categories = JsonConvert.DeserializeObject<List<CategoryViewModel>>(categoryData); // Category model

                    // Set up ViewModel with both product and categories
                    var viewModel = new ProductDetailsViewModel
                    {
                        Product = product,
                        Categories = categories
                    };

                    // Return the product details view with the product data
                    return View(viewModel);
                }
                else
                {
                    // Handle if API call fails
                    return View("Error", new string[] { "Unable to fetch product details from the API." });
                }
            }
            catch (Exception e)
            {
                // Handle exceptions during API call
                return View("Error", new string[] { e.Message });
            }
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost("ProductManagement/UploadImages/{productId}")]
        public async Task<IActionResult> UploadImages(int productId, [FromForm] List<IFormFile> files)
        {
            try
            {
                // Đường dẫn lưu ảnh trong thư mục wwwroot
                var uploadPath = Path.Combine(_env.WebRootPath, "Images", "Product", productId.ToString());

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // Lưu ảnh vào thư mục
                foreach (var file in files)
                {
                    var filePath = Path.Combine(uploadPath, file.FileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);
                }

                // Redirect lại sau khi upload xong (hoặc có thể render 1 view khác nếu cần)
                return RedirectToAction("ProductDetails", new { productId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
    public class ProductDetailsViewModel
    {
        public ProductViewModelById Product { get; set; }
        public List<CategoryViewModel> Categories { get; set; }
    }
}