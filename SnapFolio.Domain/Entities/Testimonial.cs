namespace SnapFolio.Domain.Entities;

public class Testimonial : BaseEntity
{
    public string ClientName { get; set; } = null!;
    public string ClientJobTitle { get; set; } = null!;
    public string Content { get; set; } = null!;
    public string? PhotoUrl { get; set; }
}

