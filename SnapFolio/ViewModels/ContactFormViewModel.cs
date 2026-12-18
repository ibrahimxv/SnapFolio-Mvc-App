using System.ComponentModel.DataAnnotations;

namespace SnapFolio.ViewModels;

public class ContactFormViewModel
{
    [Required(ErrorMessage = "Adınızı daxil edin.")]
    [StringLength(150, ErrorMessage = "Ad 150 simvoldan uzun ola bilməz.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email ünvanınızı daxil edin.")]
    [EmailAddress(ErrorMessage = "Düzgün email ünvanı daxil edin.")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mövzu daxil edin.")]
    [StringLength(250, ErrorMessage = "Mövzu 250 simvoldan uzun ola bilməz.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesajınızı yazın.")]
    [StringLength(4000, ErrorMessage = "Mesaj 4000 simvoldan uzun ola bilməz.")]
    public string Message { get; set; } = string.Empty;
}

