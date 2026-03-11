using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace keeltekool.Models
{
    public class Koolitus
    {
        public int Id { get; set; }

        [Required]
        public int KeelekursusId { get; set; }

        [ForeignKey("KeelekursusId")]
        public virtual Keelekursus Keelekursus { get; set; } = null!;

        [Required]
        public int OpetajaId { get; set; }

        [ForeignKey("OpetajaId")]
        public virtual Opetaja Opetaja { get; set; } = null!;

        [Required(ErrorMessage = "Alguskuupäev on kohustuslik")]
        [Display(Name = "Alguskuupäev")]
        [DataType(DataType.Date)]
        public DateTime AlgusKuupaev { get; set; }

        [Required(ErrorMessage = "Lõppkuupäev on kohustuslik")]
        [Display(Name = "Lõppkuupäev")]
        [DataType(DataType.Date)]
        public DateTime LoppKuupaev { get; set; }

        [Required(ErrorMessage = "Hind on kohustuslik")]
        [Display(Name = "Hind (€)")]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Hind { get; set; }

        [Required(ErrorMessage = "Maksimaalne osalejate arv on kohustuslik")]
        [Display(Name = "Maksimaalne osalejaid")]
        [Range(1, 50)]
        public int MaxOsalejaid { get; set; }

        public virtual ICollection<Registreerimine> Registreerimised { get; set; } = new List<Registreerimine>();
    }
}
