using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mostafa.Models;
using System.Diagnostics;

namespace mostafa.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var vm = new HomeViewModel
            {
                Profile = _context.Profiles.FirstOrDefault() ?? new SiteProfile(),
                Projects = _context.Projects.OrderByDescending(p => p.CreatedAt).ToList(),
                Skills = _context.Skills.ToList()
            };
            return View(vm);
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
    }
}
