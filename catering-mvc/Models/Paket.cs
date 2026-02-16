using System.ComponentModel.DataAnnotations;

namespace catering_mvc.Models
{
    public class Paket
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv paketa je obavezan.")]
        [Display(Name = "Naziv paketa")]
        [StringLength(100, ErrorMessage = "Naziv ne smije biti duži od 100 karaktera.")]
        public string Naziv { get; set; } = string.Empty;

        [Display(Name = "Opis paketa")]
        [StringLength(500, ErrorMessage = "Opis ne smije biti duži od 500 karaktera.")]
        public string Opis { get; set; } = string.Empty;

        [Display(Name = "Broj menija")]
        [Range(1, int.MaxValue, ErrorMessage = "Broj menija mora biti veći od 0.")]
        public int BrojMenija { get; set; }

        [Display(Name = "Dodatne usluge")]
        [StringLength(300, ErrorMessage = "Opis dodatnih usluga ne smije biti duži od 300 karaktera.")]
        public string DodatneUsluge { get; set; } = string.Empty;

        public virtual ICollection<Meni> Meniji { get; set; } = new List<Meni>();
    }
}