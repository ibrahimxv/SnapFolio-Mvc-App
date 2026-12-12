namespace SnapFolio.Models;

public class Counter : BaseEntity
{
    public string Title { get; set; } = null!;
    public int Value { get; set; }
    public string Icon { get; set; } = null!;
}
