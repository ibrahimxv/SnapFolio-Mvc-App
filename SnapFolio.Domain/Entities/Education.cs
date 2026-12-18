namespace SnapFolio.Domain.Entities;

public class Education : BaseEntity
{
    public string Degree { get; set; } = null!;
    public string Institution { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Description { get; set; }
}

