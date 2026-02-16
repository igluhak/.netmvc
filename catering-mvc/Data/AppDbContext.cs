using Microsoft.EntityFrameworkCore;
using catering_mvc.Models;

namespace catering_mvc.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Paket> Paketi { get; set; }
        public DbSet<Meni> Meniji { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // Paket configuration
            modelBuilder.Entity<Paket>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Naziv).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Opis).HasMaxLength(500);
                entity.Property(p => p.DodatneUsluge).HasMaxLength(300);
                entity.HasMany(p => p.Meniji)
                      .WithOne(m => m.Paket)
                      .HasForeignKey(m => m.PaketId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Meni configuration
            modelBuilder.Entity<Meni>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Naziv).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Opis).HasMaxLength(500);
                entity.Property(m => m.CijenaPoOsobi).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(m => m.MinimalniBrojOsoba).IsRequired();
                entity.Property(m => m.Predjelo).IsRequired().HasMaxLength(200);
                entity.Property(m => m.GlavnoJelo).IsRequired().HasMaxLength(200);
                entity.Property(m => m.Desert).IsRequired().HasMaxLength(200);
                entity.Property(m => m.Pice).IsRequired().HasMaxLength(200);
            });

            // Seed data
            modelBuilder.Entity<Paket>().HasData(
                new Paket
                {
                    Id = 1,
                    Naziv = "Osnovni paket",
                    Opis = "Standardni catering paket za manje događaje",
                    BrojMenija = 3,
                    DodatneUsluge = "Postava stola, serviranje"
                },
                new Paket
                {
                    Id = 2,
                    Naziv = "Premium paket",
                    Opis = "Luksuzni catering paket za posebne prilike",
                    BrojMenija = 5,
                    DodatneUsluge = "Postava stola, serviranje, dekoracija, glazba"
                },
                new Paket
                {
                    Id = 3,
                    Naziv = "Poslovni paket",
                    Opis = "Paket prilagođen poslovnim događajima",
                    BrojMenija = 2,
                    DodatneUsluge = "Prezentacijska oprema, WiFi, catering servis"
                }
            );

            modelBuilder.Entity<Meni>().HasData(
                new Meni
                {
                    Id = 1,
                    Naziv = "Traditionalni meni",
                    Opis = "Klasični hrvatski meni sa domaćim okusima",
                    CijenaPoOsobi = 25.50m,
                    MinimalniBrojOsoba = 10,
                    Predjelo = "Pršut s kojim sirom",
                    GlavnoJelo = "Pašticada s njokima",
                    Desert = "Fritule",
                    Pice = "Crno vino, bijelo vino, sokovi",
                    PaketId = 1
                },
                new Meni
                {
                    Id = 2,
                    Naziv = "Mediteranski meni",
                    Opis = "Svježi mediteranski okusi uz more",
                    CijenaPoOsobi = 32.00m,
                    MinimalniBrojOsoba = 8,
                    Predjelo = "Bruschetta s paradajzom",
                    GlavnoJelo = "Riba na žaru s prilogom",
                    Desert = "Tiramisu",
                    Pice = "Prosecco, bijelo vino, prirodna voda",
                    PaketId = 1
                },
                new Meni
                {
                    Id = 3,
                    Naziv = "Gourmet meni",
                    Opis = "Ekskluzivan meni za zahtjevne goste",
                    CijenaPoOsobi = 65.00m,
                    MinimalniBrojOsoba = 6,
                    Predjelo = "Tartar od tune",
                    GlavnoJelo = "Jagnjeća plećka s trufama",
                    Desert = "Čokoladni fondant",
                    Pice = "Champagne, premium vina",
                    PaketId = 2
                },
                new Meni
                {
                    Id = 4,
                    Naziv = "Vegetarijanski meni",
                    Opis = "Zdrav i ukusan vegetarijanski izbor",
                    CijenaPoOsobi = 22.00m,
                    MinimalniBrojOsoba = 5,
                    Predjelo = "Hummus s povrćem",
                    GlavnoJelo = "Ratatouille s quinoam",
                    Desert = "Voćna salata",
                    Pice = "Prirodni sokovi, zeleni čaj",
                    PaketId = 1
                },
                new Meni
                {
                    Id = 5,
                    Naziv = "Poslovni lunch",
                    Opis = "Brz i ukusan obrok za poslovne prilike",
                    CijenaPoOsobi = 18.50m,
                    MinimalniBrojOsoba = 15,
                    Predjelo = "Juha od povrća",
                    GlavnoJelo = "Piletina sa salatom",
                    Desert = "Voće",
                    Pice = "Kava, čaj, voda",
                    PaketId = 3
                }
            );
        }
    }
}