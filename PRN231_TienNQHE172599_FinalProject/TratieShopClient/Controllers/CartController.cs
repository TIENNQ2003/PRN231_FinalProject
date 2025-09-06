using Microsoft.AspNetCore.Mvc;

namespace TratieShopClient.Controllers
{
    public class CartController : Controller
    {
        public IActionResult CartDetail()
        {
            return View();
        }
        public IActionResult CartContact()
        {
            return View();
        }
        public IActionResult CartContactByNow()
        {
            return View();
        }
    }
}
