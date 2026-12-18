namespace SnapFolio.Domain.Entities;

public class Project : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public string? ProjectUrl { get; set; }

    public Guid ProjectCategoryId { get; set; }
    public ProjectCategory ProjectCategory { get; set; } = null!;
}

