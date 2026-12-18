namespace SnapFolio.Domain.Entities;

public class ProjectCategory : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}

