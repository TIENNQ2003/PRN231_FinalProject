using BusinessObject.DTO.Category;
using BusinessObject.DTO.Product;
using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;

namespace TratieShopClient.Controllers
{
    public class ProductUserController : Controller
    {
        private readonly HttpClient client;
        private readonly string ApiUrl;

        public ProductUserController(ILogger<HomeController> logger)
        {
            client = new HttpClient();
            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            ApiUrl = "https://localhost:7161/api/Products";
        }

        public async Task<IActionResult> ProductList(string keyword = "", string sort = "1", int currentPage = 1,
                                                List<string>? selectedCategories = null,
                                                List<string>? selectedPrices = null)
        {
            // Gọi API lấy danh sách tất cả sản phẩm
            var response = await client.GetAsync($"{ApiUrl}");
            if (!response.IsSuccessStatusCode)
            {
                return View(new ProductListViewModel
                {
                    Products = new List<ProductViewModel>(),
                    Categories = new List<CategoryViewModel>()
                });
            }

            var json = await response.Content.ReadAsStringAsync();
            var products = JsonConvert.DeserializeObject<List<ProductViewModel>>(json);

            // Lọc theo category
            if (selectedCategories?.Any() == true)
            {
                products = products.Where(p => selectedCategories.Contains(p.CategoryId.ToString())).ToList();
            }

            // Lọc theo giá
            if (selectedPrices?.Any() == true)
            {
                products = products.Where(p =>
                    (selectedPrices.Contains("0") && p.UnitPrice < 1_000_000) ||
                    (selectedPrices.Contains("1") && p.UnitPrice >= 1_000_000 && p.UnitPrice < 5_000_000) ||
                    (selectedPrices.Contains("2") && p.UnitPrice >= 5_000_000 && p.UnitPrice < 10_000_000) ||
                    (selectedPrices.Contains("3") && p.UnitPrice >= 10_000_000)
                ).ToList();
            }

            // Lọc theo từ khóa
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                products = products.Where(p => p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase) || p.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // Sắp xếp
            products = sort switch
            {
                "0" => products.OrderByDescending(p => p.ProductId).ToList(),
                "1" => products.OrderBy(p => p.ProductId).ToList(),
                "2" => products.OrderBy(p => p.UnitPrice).ToList(),
                "3" => products.OrderByDescending(p => p.UnitPrice).ToList(),
                _ => products
            };

            // Phân trang
            int pageSize = 8;
            int totalItems = products.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            products = products.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            // Lấy danh sách categories từ API
            var categoryRes = await client.GetAsync("https://localhost:7161/api/Categories");
            var categoryJson = await categoryRes.Content.ReadAsStringAsync();
            var categories = JsonConvert.DeserializeObject<List<CategoryViewModel>>(categoryJson);

            return View(new ProductListViewModel
            {
                Products = products,
                Categories = categories,
                CurrentPage = currentPage,
                TotalPage = totalPages,
                SelectedCategories = selectedCategories ?? new List<string>(),
                SelectedPrices = selectedPrices ?? new List<string>(),
                Keyword = keyword,
                Sort = sort
            });
        }

        public async Task<IActionResult> ProductDetail(int id)
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync($"{ApiUrl}/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    return View("Error", new string[] { "Không thể lấy thông tin sản phẩm từ API." });
                }

                string data = await response.Content.ReadAsStringAsync();
                var product = JsonConvert.DeserializeObject<ProductViewModelById>(data);

                if (product == null)
                {
                    return View("Error", new string[] { "Sản phẩm không tồn tại hoặc có lỗi khi đọc dữ liệu." });
                }

                HttpResponseMessage responseList = await client.GetAsync($"{ApiUrl}/GetRelatedProducts?productId={id}");

                if (!responseList.IsSuccessStatusCode)
                {
                    return View("Error", new string[] { "Không thể lấy danh sách sản phẩm từ API." });
                }

                string dataList = await responseList.Content.ReadAsStringAsync();
                var products = JsonConvert.DeserializeObject<List<ProductViewModel>>(dataList);

                if (products == null)
                {
                    return View("Error", new string[] { "Không có dữ liệu sản phẩm hợp lệ." });
                }
                var model = new ProductDetailViewModelMVC
                {
                    Product = product,
                    RelatedProducts = products
                };

                return View(model);
            }
            catch (Exception e)
            {
                return View("Error", new string[] { e.Message });
            }
        }
    }

    public class ProductDetailViewModelMVC
    {
        public ProductViewModelById Product { get; set; }
        public List<ProductViewModel> RelatedProducts { get; set; }
    }
    public class ProductListViewModel
    {
        public List<ProductViewModel> Products { get; set; }
        public List<CategoryViewModel> Categories { get; set; }

        public int CurrentPage { get; set; }
        public int TotalPage { get; set; }

        public List<string> SelectedCategories { get; set; }
        public List<string> SelectedPrices { get; set; }

        public string Keyword { get; set; }
        public string Sort { get; set; }
    }
}
