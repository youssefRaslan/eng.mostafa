using System.ComponentModel.DataAnnotations;

namespace mostafa.Models
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100)]
        public int Proficiency { get; set; } = 0;
    }
}