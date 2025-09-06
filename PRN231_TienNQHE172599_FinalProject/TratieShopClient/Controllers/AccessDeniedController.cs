using Microsoft.AspNetCore.Mvc;

namespace TratieShopClient.Controllers
{
    public class AccessDeniedController : Controller
    {
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
