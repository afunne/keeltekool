using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace keeltekool.Models
{
    public enum RegistreerimiseStaatus
    {
        Ootel,
        Kinnitatud,
        Tyhistatud
    }

    public class Registreerimine
    {
        public int Id { get; set; }

        [Required]
        public int KoolitusId { get; set; }

        [ForeignKey("KoolitusId")]
        public virtual Koolitus Koolitus { get; set; } = null!;

        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;

        [ForeignKey("ApplicationUserId")]
        public virtual ApplicationUser User { get; set; } = null!;

        [Display(Name = "Staatus")]
        public RegistreerimiseStaatus Staatus { get; set; } = RegistreerimiseStaatus.Ootel;

        [Display(Name = "Registreerimise kuupäev")]
        public DateTime RegistreerimiseKuupaev { get; set; } = DateTime.Now;
    }
}
