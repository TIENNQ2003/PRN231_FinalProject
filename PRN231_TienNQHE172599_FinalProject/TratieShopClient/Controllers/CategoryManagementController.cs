using Microsoft.AspNetCore.Mvc;

namespace TratieShopClient.Controllers
{
    public class CategoryManagementController : Controller
    {
        public IActionResult CategoryList()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Update(int id)
        {
            return View();
        }
    }
}
