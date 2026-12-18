namespace SnapFolio.Application.DTOs;

public class HomeDataDto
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
}

public record SocialLinkDto(Guid Id, string Platform, string Url, string Icon);

public record ProfileDto(
    Guid Id,
    string FullName,
    string Title,
    string Intro,
    string AboutText,
    string ProfileImageUrl,
    string Email,
    string Phone,
    string Location,
    DateTime? BirthDate,
    string? Website,
    bool IsAvailableForFreelance,
    IReadOnlyList<SocialLinkDto> SocialLinks);

public record ExperienceDto(
    Guid Id,
    string Position,
    string Company,
    DateTime StartDate,
    DateTime? EndDate,
    string Description);

public record EducationDto(
    Guid Id,
    string Degree,
    string Institution,
    DateTime StartDate,
    DateTime? EndDate,
    string? Description);

public record SkillDto(Guid Id, string Name, int Percentage);

public record ProjectCategoryDto(Guid Id, string Name, string FilterKey);

public record ProjectDto(
    Guid Id,
    string Title,
    string Description,
    string ImageUrl,
    string? ProjectUrl,
    Guid ProjectCategoryId,
    string CategoryName,
    string CategoryFilterKey);

public record ServiceDto(Guid Id, string Title, string Description, string Icon);

public record TestimonialDto(
    Guid Id,
    string ClientName,
    string ClientJobTitle,
    string Content,
    string? PhotoUrl);

public record CounterDto(Guid Id, string Title, int Value, string Icon);

