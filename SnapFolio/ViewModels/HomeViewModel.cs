using SnapFolio.Models;

namespace SnapFolio.ViewModels;

public class HomeViewModel
{
    public Profile? Profile { get; set; }
    public List<Experience> Experiences { get; set; } = new();
    public List<Education> Educations { get; set; } = new();
    public List<Skill> Skills { get; set; } = new();
    public List<ProjectCategory> ProjectCategories { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
    public List<Service> Services { get; set; } = new();
    public List<Testimonial> Testimonials { get; set; } = new();
    public List<Counter> Counters { get; set; } = new();
}
