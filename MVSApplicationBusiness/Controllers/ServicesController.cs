using Microsoft.AspNetCore.Mvc;

namespace MVSApplicationBusiness.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
