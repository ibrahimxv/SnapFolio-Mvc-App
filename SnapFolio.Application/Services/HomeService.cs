using System.Text;
using SnapFolio.Application.DTOs;
using SnapFolio.Application.Interfaces;
using SnapFolio.Domain.Entities;
using SnapFolio.Domain.Interfaces;

namespace SnapFolio.Application.Services;

public class HomeService : IHomeService
{
    private readonly IUnitOfWork _unitOfWork;

    public HomeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<HomeDataDto> GetHomeDataAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _unitOfWork.Profiles.GetPrimaryWithSocialLinksAsync(cancellationToken);
        var experiences = await _unitOfWork.Experiences.GetAllAsync(cancellationToken);
        var educations = await _unitOfWork.Educations.GetAllAsync(cancellationToken);
        var skills = await _unitOfWork.Skills.GetAllAsync(cancellationToken);
        var categories = await _unitOfWork.ProjectCategories.GetAllAsync(cancellationToken);
        var projects = await _unitOfWork.Projects.GetAllWithCategoryAsync(cancellationToken);
        var services = await _unitOfWork.Services.GetAllAsync(cancellationToken);
        var testimonials = await _unitOfWork.Testimonials.GetAllAsync(cancellationToken);
        var counters = await _unitOfWork.Counters.GetAllAsync(cancellationToken);

        return new HomeDataDto
        {
            Profile = profile is null ? null : MapProfile(profile),
            Experiences = experiences
                .OrderByDescending(e => e.StartDate)
                .Select(e => new ExperienceDto(e.Id, e.Position, e.Company, e.StartDate, e.EndDate, e.Description))
                .ToList(),
            Educations = educations
                .OrderByDescending(e => e.StartDate)
                .Select(e => new EducationDto(e.Id, e.Degree, e.Institution, e.StartDate, e.EndDate, e.Description))
                .ToList(),
            Skills = skills
                .Select(s => new SkillDto(s.Id, s.Name, s.Percentage))
                .ToList(),
            ProjectCategories = categories
                .Select(c => new ProjectCategoryDto(c.Id, c.Name, BuildFilterKey(c.Name, c.Id)))
                .ToList(),
            Projects = projects
                .Select(MapProject)
                .ToList(),
            Services = services
                .Select(s => new ServiceDto(s.Id, s.Title, s.Description, s.Icon))
                .ToList(),
            Testimonials = testimonials
                .Select(t => new TestimonialDto(t.Id, t.ClientName, t.ClientJobTitle, t.Content, t.PhotoUrl))
                .ToList(),
            Counters = counters
                .Select(c => new CounterDto(c.Id, c.Title, c.Value, c.Icon))
                .ToList()
        };
    }

    public async Task<ProfileDto?> GetHeaderProfileAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _unitOfWork.Profiles.GetPrimaryWithSocialLinksAsync(cancellationToken);
        return profile is null ? null : MapProfile(profile);
    }

    public async Task<ProjectDto?> GetProjectByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetByIdWithCategoryAsync(id, cancellationToken);
        return project is null ? null : MapProject(project);
    }

    public async Task<ServiceDto?> GetServiceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id, cancellationToken);
        return service is null ? null : new ServiceDto(service.Id, service.Title, service.Description, service.Icon);
    }

    private static ProfileDto MapProfile(Profile profile) =>
        new(
            profile.Id,
            profile.FullName,
            profile.Title,
            profile.Intro,
            profile.AboutText,
            profile.ProfileImageUrl,
            profile.Email,
            profile.Phone,
            profile.Location,
            profile.BirthDate,
            profile.Website,
            profile.IsAvailableForFreelance,
            profile.SocialLinks
                .Select(s => new SocialLinkDto(s.Id, s.Platform, s.Url, s.Icon))
                .ToList());

    private static ProjectDto MapProject(Project project)
    {
        var categoryName = project.ProjectCategory?.Name ?? string.Empty;
        return new ProjectDto(
            project.Id,
            project.Title,
            project.Description,
            project.ImageUrl,
            project.ProjectUrl,
            project.ProjectCategoryId,
            categoryName,
            BuildFilterKey(categoryName, project.ProjectCategoryId));
    }

    private static string BuildFilterKey(string name, Guid id)
    {
        var sb = new StringBuilder();
        var prevDash = false;

        foreach (var ch in name.Trim().ToLowerInvariant())
        {
            if (ch is >= 'a' and <= 'z' or >= '0' and <= '9')
            {
                sb.Append(ch);
                prevDash = false;
            }
            else if (!prevDash && sb.Length > 0)
            {
                sb.Append('-');
                prevDash = true;
            }
        }

        var slug = sb.ToString().Trim('-');
        return string.IsNullOrEmpty(slug)
            ? $"filter-{id:N}"
            : $"filter-{slug}";
    }
}

