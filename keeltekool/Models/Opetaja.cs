using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace keeltekool.Models
{
    public class Opetaja
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nimi on kohustuslik")]
        [Display(Name = "Nimi")]
        public string Nimi { get; set; } = string.Empty;

        [Display(Name = "Kvalifikatsioon")]
        public string? Kvalifikatsioon { get; set; }

        [Display(Name = "Foto")]
        public string? FotoPath { get; set; }

        // Seostamine: viide sisselogimise kontole
        public string? ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public virtual ApplicationUser? User { get; set; }

        public virtual ICollection<Koolitus> Koolitused { get; set; } = new List<Koolitus>();
    }
}
