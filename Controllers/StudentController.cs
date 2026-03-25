using Microsoft.AspNetCore.Mvc;

namespace ucms.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Profile()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}