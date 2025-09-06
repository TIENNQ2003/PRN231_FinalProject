using BusinessObject.DTO.Order;
using BusinessObject.DTO.OrderDetail;
using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text.Json;

namespace TratieShopClient.Controllers
{
    public class OrderManagementController : Controller
    {
        private readonly HttpClient client;
        private string ApiUrl = "";

        public OrderManagementController()
        {
            client = new HttpClient();
            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            ApiUrl = "https://localhost:7161/api/Orders";
        }
        public IActionResult OrderList()
        {
            return View();
        }
        public async Task<IActionResult> IndexAsync(int id)
        {
            OrderDetailViewModel orderDetail = null;
            HttpResponseMessage response = await client.GetAsync($"{ApiUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                OrderViewModel book = System.Text.Json.JsonSerializer.Deserialize<OrderViewModel>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            if (orderDetail == null)
            {
                return NotFound();
            }

            return View(orderDetail);
        }
        //[HttpGet]
        //public async Task<IActionResult> Details([FromQuery] int id)
        //{
        //    OrderViewModel order = null;
        //    HttpResponseMessage response = await client.GetAsync($"{ApiUrl}/{id}");

        //    if (response.IsSuccessStatusCode)
        //    {
        //        string data = await response.Content.ReadAsStringAsync();
        //         order = System.Text.Json.JsonSerializer.Deserialize<OrderViewModel>(data, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        //    }

        //    if (order == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(order);
        //}
        public IActionResult Details(int id)
        {
            return View();
        }
    }
}
