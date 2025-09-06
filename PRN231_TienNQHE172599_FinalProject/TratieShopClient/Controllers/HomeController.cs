using BusinessObject.DTO.Product;
using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net.Http.Headers;
using TratieShopClient.Models;

namespace TratieShopClient.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient client;
        private string ApiUrl = "https://localhost:7161/api/Products";

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<IActionResult> HomePage()
        {
        //    try
        //    {
        //        //    // 🛠 **Lấy token từ request**
        //        //    var token = HttpContext.Request.Headers["Authorization"].ToString();
        //        //    Console.WriteLine("Token nhận được từ Request: " + token); // Debug xem token có thực sự nhận được không

        //        //    if (string.IsNullOrEmpty(token))
        //        //    {
        //        //        return Unauthorized("Bạn chưa đăng nhập!"); // Nếu không có token, báo lỗi 401
        //        //    }

        //        // ✅ **Thêm token vào request đến API**
        //        //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));

        //        HttpResponseMessage response = await client.GetAsync(ApiUrl);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            string data = await response.Content.ReadAsStringAsync();
        //            var products = JsonConvert.DeserializeObject<List<ProductViewModel>>(data);

        //            var model = new HomePageViewModel
        //            {
        //                NewestProducts = products.Where(p => p.IsDeleted==false && p.Status==true).OrderBy(p => p.ProductId).Take(4).ToList(),
        //                SalestProducts = products.Where(p => p.IsDeleted == false && p.Status == true).OrderByDescending(p => p.Discount).Take(4).ToList()
        //            };

        //            return View(model);
        //        }
        //        else
        //        {
        //            return View("Error", new string[] { "Không thể tải dữ liệu từ API." });
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        return View("Error", new string[] { e.Message });
        //    }
        //}
        //public async Task<IActionResult> ProductDetail(int id)
        //{
        //    try
        //    {
        //        // 🔹 **Lấy token từ request header**
        //        var token = HttpContext.Request.Headers["Authorization"].ToString();
        //        if (string.IsNullOrEmpty(token))
        //        {
        //            return Unauthorized("Bạn chưa đăng nhập!");
        //        }

        //        // 🛠 **Thêm token vào request khi gọi API**
        //        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));

        //        HttpResponseMessage response = await client.GetAsync($"{ApiUrl}/{id}");

        //        if (response.IsSuccessStatusCode)
        //        {
        //            string data = await response.Content.ReadAsStringAsync();
        //            var product = JsonConvert.DeserializeObject<ProductViewModelById>(data);
        //            return View(product);
        //        }
        //        else
        //        {
        //            return View("Error", new string[] { "Không thể tải dữ liệu sản phẩm từ API." });
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        return View("Error", new string[] { e.Message });
        //    }
        return View();
        }
    }
    public class HomePageViewModel
    {
        public List<ProductViewModel> NewestProducts { get; set; }
        public List<ProductViewModel> SalestProducts { get; set; }
    }
}
