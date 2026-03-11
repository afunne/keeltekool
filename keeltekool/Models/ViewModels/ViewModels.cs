using System.ComponentModel.DataAnnotations;

namespace keeltekool.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "E-post on kohustuslik")]
        [EmailAddress]
        [Display(Name = "E-post")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parool on kohustuslik")]
        [DataType(DataType.Password)]
        [Display(Name = "Parool")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Jäta mind meelde")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Nimi on kohustuslik")]
        [Display(Name = "Täisnimi")]
        public string Nimi { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-post on kohustuslik")]
        [EmailAddress]
        [Display(Name = "E-post")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parool on kohustuslik")]
        [StringLength(100, ErrorMessage = "Parool peab olema vähemalt {2} tähemärki pikk.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Parool")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Kinnita parool")]
        [Compare("Password", ErrorMessage = "Paroolid ei kattu.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LisaOpetajaViewModel
    {
        [Required(ErrorMessage = "Nimi on kohustuslik")]
        [Display(Name = "Täisnimi")]
        public string Nimi { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-post on kohustuslik")]
        [EmailAddress]
        [Display(Name = "E-post")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parool on kohustuslik")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Parool peab olema vähemalt 6 tähemärki.")]
        [DataType(DataType.Password)]
        [Display(Name = "Ajutine parool")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Kvalifikatsioon")]
        public string? Kvalifikatsioon { get; set; }

        [Display(Name = "Foto")]
        public IFormFile? Foto { get; set; }
    }

    public class KoolitusViewModel
    {
        public Koolitus Koolitus { get; set; } = null!;
        public int OsalejaidArv { get; set; }
        public bool GruppTais { get; set; }
        public bool OnRegistreeritud { get; set; }
    }

    public class MuutaOpetajaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nimi on kohustuslik")]
        [Display(Name = "Täisnimi")]
        public string Nimi { get; set; } = string.Empty;

        [Display(Name = "Kvalifikatsioon")]
        public string? Kvalifikatsioon { get; set; }

        [Display(Name = "Uus foto (valikuline)")]
        public IFormFile? Foto { get; set; }

        public string? OlemasolevFotoPath { get; set; }
    }

    public class SendEmailViewModel
    {
        public int KoolitusId { get; set; }
        [Required(ErrorMessage = "Teema on kohustuslik")]
        [Display(Name = "Teema")]
        public string Teema { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sõnum on kohustuslik")]
        [Display(Name = "Sõnum")]
        public string Sonnum { get; set; } = string.Empty;
    }
}
