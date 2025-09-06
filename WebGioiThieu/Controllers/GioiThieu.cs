using Microsoft.AspNetCore.Mvc;

namespace WebGioiThieu.Controllers
{
    public class GioiThieu : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
