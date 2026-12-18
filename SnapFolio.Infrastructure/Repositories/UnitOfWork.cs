using SnapFolio.Domain.Entities;
using SnapFolio.Domain.Interfaces;
using SnapFolio.Infrastructure.Persistence;

namespace SnapFolio.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Profiles = new ProfileRepository(context);
        SocialLinks = new GenericRepository<SocialLink>(context);
        Skills = new GenericRepository<Skill>(context);
        Experiences = new GenericRepository<Experience>(context);
        Educations = new GenericRepository<Education>(context);
        ProjectCategories = new GenericRepository<ProjectCategory>(context);
        Projects = new ProjectRepository(context);
        Services = new GenericRepository<Service>(context);
        Testimonials = new GenericRepository<Testimonial>(context);
        Counters = new GenericRepository<Counter>(context);
        ContactMessages = new GenericRepository<ContactMessage>(context);
    }

    public IProfileRepository Profiles { get; }
    public IGenericRepository<SocialLink> SocialLinks { get; }
    public IGenericRepository<Skill> Skills { get; }
    public IGenericRepository<Experience> Experiences { get; }
    public IGenericRepository<Education> Educations { get; }
    public IGenericRepository<ProjectCategory> ProjectCategories { get; }
    public IProjectRepository Projects { get; }
    public IGenericRepository<Service> Services { get; }
    public IGenericRepository<Testimonial> Testimonials { get; }
    public IGenericRepository<Counter> Counters { get; }
    public IGenericRepository<ContactMessage> ContactMessages { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}

