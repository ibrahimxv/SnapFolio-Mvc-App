namespace SnapFolio.Domain.Entities;

public class Profile : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Intro { get; set; } = null!;
    public string AboutText { get; set; } = null!;
    public string ProfileImageUrl { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Location { get; set; } = null!;
    public DateTime? BirthDate { get; set; }
    public string? Website { get; set; }
    public bool IsAvailableForFreelance { get; set; }

    public ICollection<SocialLink> SocialLinks { get; set; } = new List<SocialLink>();
}

