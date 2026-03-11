using System.ComponentModel.DataAnnotations;

namespace keeltekool.Models
{
    public class Keelekursus
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nimetus on kohustuslik")]
        [Display(Name = "Kursuse nimetus")]
        public string Nimetus { get; set; } = string.Empty;

        [Required(ErrorMessage = "Keel on kohustuslik")]
        [Display(Name = "Keel")]
        public string Keel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tase on kohustuslik")]
        [Display(Name = "Tase")]
        public string Tase { get; set; } = string.Empty; // A1, A2, B1, B2, C1, C2

        [Display(Name = "Kirjeldus")]
        public string? Kirjeldus { get; set; }

        public virtual ICollection<Koolitus> Koolitused { get; set; } = new List<Koolitus>();
    }
}
