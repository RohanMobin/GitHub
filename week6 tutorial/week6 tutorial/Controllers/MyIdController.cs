using Microsoft.AspNetCore.Mvc;

namespace week6_tutorial.Controllers
{
    public class MyIdController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult DescribeMyself(string name)
        {

            return View();
        }
    }
}
