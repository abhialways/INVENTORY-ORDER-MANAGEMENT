using Microsoft.AspNetCore.Mvc;

namespace Asp.NetCore_Inventory_Order_Management_System.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return Content("Test page - application is working!");
        }
    }
}