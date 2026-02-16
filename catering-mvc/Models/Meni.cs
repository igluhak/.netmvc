using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace catering_mvc.Models
{
    public class Meni
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv menija je obavezan.")]
        [Display(Name = "Naziv menija")]
        [StringLength(100, ErrorMessage = "Naziv ne smije biti duži od 100 karaktera.")]
        public string Naziv { get; set; } = string.Empty;

        [Display(Name = "Opis menija")]
        [StringLength(500, ErrorMessage = "Opis ne smije biti duži od 500 karaktera.")]
        public string Opis { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cijena po osobi je obavezna.")]
        [Display(Name = "Cijena po osobi (€)")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 9999.99, ErrorMessage = "Cijena mora biti između 0.01 i 9999.99 €.")]
        public decimal CijenaPoOsobi { get; set; }

        [Required(ErrorMessage = "Minimalan broj osoba je obavezan.")]
        [Display(Name = "Minimalan broj osoba")]
        [Range(1, 1000, ErrorMessage = "Minimalan broj osoba mora biti između 1 i 1000.")]
        public int MinimalniBrojOsoba { get; set; }

        [Required(ErrorMessage = "Predjelo je obavezno.")]
        [Display(Name = "Predjelo")]
        [StringLength(200, ErrorMessage = "Opis predjela ne smije biti duži od 200 karaktera.")]
        public string Predjelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Glavno jelo je obavezno.")]
        [Display(Name = "Glavno jelo")]
        [StringLength(200, ErrorMessage = "Opis glavnog jela ne smije biti duži od 200 karaktera.")]
        public string GlavnoJelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Desert je obavezan.")]
        [Display(Name = "Desert")]
        [StringLength(200, ErrorMessage = "Opis deserta ne smije biti duži od 200 karaktera.")]
        public string Desert { get; set; } = string.Empty;

        [Required(ErrorMessage = "Piće je obavezno.")]
        [Display(Name = "Piće")]
        [StringLength(200, ErrorMessage = "Opis pića ne smije biti duži od 200 karaktera.")]
        public string Pice { get; set; } = string.Empty;

        [Display(Name = "Paket")]
        [ForeignKey("Paket")]
        public int PaketId { get; set; }

        // Navigation property
        public virtual Paket Paket { get; set; } = null!;
    }
}