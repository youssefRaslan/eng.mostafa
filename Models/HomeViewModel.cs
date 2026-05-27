namespace mostafa.Models
{
    public class HomeViewModel
    {
        public SiteProfile Profile { get; set; } = new SiteProfile();
        public IEnumerable<Project> Projects { get; set; } = new List<Project>();
        public IEnumerable<Skill> Skills { get; set; } = new List<Skill>();
    }
}