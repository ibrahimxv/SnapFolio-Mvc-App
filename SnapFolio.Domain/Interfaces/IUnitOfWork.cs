using SnapFolio.Domain.Entities;

namespace SnapFolio.Domain.Interfaces;

public interface IUnitOfWork
{
    IProfileRepository Profiles { get; }
    IGenericRepository<SocialLink> SocialLinks { get; }
    IGenericRepository<Skill> Skills { get; }
    IGenericRepository<Experience> Experiences { get; }
    IGenericRepository<Education> Educations { get; }
    IGenericRepository<ProjectCategory> ProjectCategories { get; }
    IProjectRepository Projects { get; }
    IGenericRepository<Service> Services { get; }
    IGenericRepository<Testimonial> Testimonials { get; }
    IGenericRepository<Counter> Counters { get; }
    IGenericRepository<ContactMessage> ContactMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

