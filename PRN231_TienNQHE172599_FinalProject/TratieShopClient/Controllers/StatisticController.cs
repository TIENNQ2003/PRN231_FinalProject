using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace TratieShopClient.Controllers
{
    public class StatisticController : Controller
    {
        //private readonly HttpClient _httpClient;

        //public StatisticController()
        //{
        //    _httpClient = new HttpClient();
        //}

        public IActionResult Index()
        {
            return View();
        }
    }
}
