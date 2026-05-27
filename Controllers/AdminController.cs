using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using mostafa.Models;

namespace mostafa.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity!.IsAuthenticated) return RedirectToAction("Dashboard");
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (username == "mostafa" && password == "mos134")
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, username) };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
                return RedirectToAction("Dashboard");
            }
            TempData["Error"] = "Invalid credentials";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult Dashboard()
        {
            var profile = _context.Profiles.FirstOrDefault();
            ViewBag.Profile = profile;

            ViewBag.Skills = _context.Skills.ToList();

            var projects = _context.Projects.OrderByDescending(p => p.CreatedAt).ToList();
            return View(projects);
        }

        private async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return string.Empty;

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/uploads/" + uniqueFileName;
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(SiteProfile model, IFormFile? ImageFile, IFormFile? CvFileUp)
        {
            var profile = _context.Profiles.FirstOrDefault();
            if (profile != null)
            {
                profile.Name = model.Name;
                profile.Title = model.Title;
                profile.AboutDescription = model.AboutDescription;
                profile.Email = model.Email;
        
                profile.LinkedinUrl = model.LinkedinUrl;
         
                profile.YearsExperience = model.YearsExperience;

                if (ImageFile != null)
                {
                    profile.ProfileImage = await UploadFileAsync(ImageFile);
                }

                if (CvFileUp != null)
                {
                    profile.CvFile = await UploadFileAsync(CvFileUp);
                }

                _context.SaveChanges();
                TempData["Success"] = "Profile updated successfully!";
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> AddProject(Project model, IFormFile? ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null)
                {
                    model.ImageUrl = await UploadFileAsync(ImageFile);
                }

                _context.Projects.Add(model);
                _context.SaveChanges();
                TempData["Success"] = "Project added successfully!";
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> EditProject(Project model, IFormFile? ImageFile)
        {
            var p = _context.Projects.Find(model.Id);
            if(p != null)
            {
                p.Title = model.Title;
                p.Category = model.Category;
                p.Technologies = model.Technologies;

                if (ImageFile != null)
                {
                    p.ImageUrl = await UploadFileAsync(ImageFile);
                }

                _context.SaveChanges();
                TempData["Success"] = "Project updated successfully!";
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult DeleteProject(int id)
        {
            var p = _context.Projects.Find(id);
            if (p != null)
            {
                _context.Projects.Remove(p);
                _context.SaveChanges();
                TempData["Success"] = "Project deleted successfully!";
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult AddSkill(Skill model)
        {
            if (ModelState.IsValid)
            {
                _context.Skills.Add(model);
                _context.SaveChanges();
                TempData["Success"] = "Skill added successfully!";
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult EditSkill(Skill model)
        {
            var s = _context.Skills.Find(model.Id);
            if(s != null)
            {
                s.Name = model.Name;
                s.Proficiency = model.Proficiency;
                _context.SaveChanges();
                TempData["Success"] = "Skill updated successfully!";
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult DeleteSkill(int id)
        {
            var s = _context.Skills.Find(id);
            if (s != null)
            {
                _context.Skills.Remove(s);
                _context.SaveChanges();
                TempData["Success"] = "Skill deleted successfully!";
            }
            return RedirectToAction("Dashboard");
        }
    }
}