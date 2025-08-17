using Company.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Company.Controllers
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
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public async Task  GetId(int id)
        {
            await this.Response.WriteAsync($" your code is {id}");
           //return "Hello World";
        }
        public IActionResult GetName()
        {
            
      
             return Content("Hello World from GetName method", "text/plain");

        }
        public IActionResult GetEmp([FromBody]Employee emp)
        {
            return Json(new Employee { code = emp.code, Id = emp.Id, Name = emp.Name });

        }
    }
}
