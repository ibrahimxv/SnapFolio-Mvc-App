namespace SnapFolio.Domain.Entities;

public class Experience : BaseEntity
{
    public string Position { get; set; } = null!;
    public string Company { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Description { get; set; } = null!;
}

