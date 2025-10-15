using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Omars_Project.Models;

namespace Omars_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {


            int t = Student.GetTotalStudents();
            ViewBag.st2 = t;


            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ManageStudent()
        {
            List<Student> students = Student.GetStudentsFromDB();
            return View(students);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
