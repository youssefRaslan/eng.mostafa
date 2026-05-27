using System.ComponentModel.DataAnnotations;

namespace mostafa.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        public string Technologies { get; set; } = string.Empty; // Store as comma-separated

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string ImageUrl { get; set; } = string.Empty;
    }
}