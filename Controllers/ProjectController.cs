using Microsoft.AspNetCore.Mvc;

namespace mostafa.Controllers
{
    public class ProjectController : Controller
    {
        public IActionResult Details(int id)
        {
            // Fetch project from database using id
            var project = new
            {
                Id = id,
                Title = "High-Rise Steel Tower",
                Description = "A 50-story commercial building using advanced steel frame construction.",
                Client = "Global Enterprises",
                Role = "Lead Structural Engineer",
                ImageUrl = "https://res.cloudinary.com/ddexoly80/image/upload/v1/projects/steel-tower"
            };

            return View(project);
        }
    }
}