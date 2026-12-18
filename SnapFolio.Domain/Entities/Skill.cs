namespace SnapFolio.Domain.Entities;

public class Skill : BaseEntity
{
    public string Name { get; set; } = null!;
    public int Percentage { get; set; }
}

