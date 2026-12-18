using SnapFolio.Application.DTOs;

namespace SnapFolio.ViewModels;

public class HomeViewModel
{
    public ProfileDto? Profile { get; set; }
    public IReadOnlyList<ExperienceDto> Experiences { get; set; } = [];
    public IReadOnlyList<EducationDto> Educations { get; set; } = [];
    public IReadOnlyList<SkillDto> Skills { get; set; } = [];
    public IReadOnlyList<ProjectCategoryDto> ProjectCategories { get; set; } = [];
    public IReadOnlyList<ProjectDto> Projects { get; set; } = [];
    public IReadOnlyList<ServiceDto> Services { get; set; } = [];
    public IReadOnlyList<TestimonialDto> Testimonials { get; set; } = [];
    public IReadOnlyList<CounterDto> Counters { get; set; } = [];
    public ContactFormViewModel ContactForm { get; set; } = new();

    public static HomeViewModel FromDto(HomeDataDto dto, ContactFormViewModel? contactForm = null) =>
        new()
        {
            Profile = dto.Profile,
            Experiences = dto.Experiences,
            Educations = dto.Educations,
            Skills = dto.Skills,
            ProjectCategories = dto.ProjectCategories,
            Projects = dto.Projects,
            Services = dto.Services,
            Testimonials = dto.Testimonials,
            Counters = dto.Counters,
            ContactForm = contactForm ?? new ContactFormViewModel()
        };
}
