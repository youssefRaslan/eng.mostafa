using System.ComponentModel.DataAnnotations;

namespace mostafa.Models
{
    public class SiteProfile
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = "Mostafa";

        public string Title { get; set; } = "Steel Structure Engineer";

        public string AboutDescription { get; set; } = "Civil Engineer specializing in the design, analysis, and implementation of complex steel structures.";

        public string ProfileImage { get; set; } = "https://via.placeholder.com/400x400/11182d/7c5cff?text=Engineer+Photo";

        public string CvFile { get; set; } = "";

        public string Email { get; set; } = "contact@example.com";

   

        public string? LinkedinUrl { get; set; } = "#";

 

        public int YearsExperience { get; set; } = 5;
    }
}