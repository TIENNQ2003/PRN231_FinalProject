using Microsoft.AspNetCore.Mvc;

namespace TratieShopClient.Controllers
{
    public class UserManagementController : Controller
    {
        public IActionResult UserList()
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
