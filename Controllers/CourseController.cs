using Microsoft.AspNetCore.Mvc;
using ucms.Filters;
using System.Diagnostics;

namespace ucms.Controllers
{
    [ActivityLogFilter]
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            Debug.WriteLine("Course Index action called");
            return View();
        }

        public IActionResult Details(int id)
        {
            Debug.WriteLine("Course Details action called");
            ViewBag.CourseId = id;
            return View();
        }

        public IActionResult TestError()
        {
            throw new Exception("This is a test exception.");
        }
    }
}