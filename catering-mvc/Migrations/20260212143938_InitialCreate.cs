using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace catering_mvc.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Paketi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    BrojMenija = table.Column<int>(type: "int", nullable: false),
                    DodatneUsluge = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paketi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Meniji",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CijenaPoOsobi = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinimalniBrojOsoba = table.Column<int>(type: "int", nullable: false),
                    Predjelo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GlavnoJelo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Desert = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Pice = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PaketId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meniji", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Meniji_Paketi_PaketId",
                        column: x => x.PaketId,
                        principalTable: "Paketi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Paketi",
                columns: new[] { "Id", "BrojMenija", "DodatneUsluge", "Naziv", "Opis" },
                values: new object[,]
                {
                    { 1, 3, "Postava stola, serviranje", "Osnovni paket", "Standardni catering paket za manje događaje" },
                    { 2, 5, "Postava stola, serviranje, dekoracija, glazba", "Premium paket", "Luksuzni catering paket za posebne prilike" },
                    { 3, 2, "Prezentacijska oprema, WiFi, catering servis", "Poslovni paket", "Paket prilagođen poslovnim događajima" }
                });

            migrationBuilder.InsertData(
                table: "Meniji",
                columns: new[] { "Id", "CijenaPoOsobi", "Desert", "GlavnoJelo", "MinimalniBrojOsoba", "Naziv", "Opis", "PaketId", "Pice", "Predjelo" },
                values: new object[,]
                {
                    { 1, 25.50m, "Fritule", "Pašticada s njokima", 10, "Traditionalni meni", "Klasični hrvatski meni sa domaćim okusima", 1, "Crno vino, bijelo vino, sokovi", "Pršut s kojim sirom" },
                    { 2, 32.00m, "Tiramisu", "Riba na žaru s prilogom", 8, "Mediteranski meni", "Svježi mediteranski okusi uz more", 1, "Prosecco, bijelo vino, prirodna voda", "Bruschetta s paradajzom" },
                    { 3, 65.00m, "Čokoladni fondant", "Jagnjeća plećka s trufama", 6, "Gourmet meni", "Ekskluzivan meni za zahtjevne goste", 2, "Champagne, premium vina", "Tartar od tune" },
                    { 4, 22.00m, "Voćna salata", "Ratatouille s quinoam", 5, "Vegetarijanski meni", "Zdrav i ukusan vegetarijanski izbor", 1, "Prirodni sokovi, zeleni čaj", "Hummus s povrćem" },
                    { 5, 18.50m, "Voće", "Piletina sa salatom", 15, "Poslovni lunch", "Brz i ukusan obrok za poslovne prilike", 3, "Kava, čaj, voda", "Juha od povrća" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Meniji_PaketId",
                table: "Meniji",
                column: "PaketId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Meniji");

            migrationBuilder.DropTable(
                name: "Paketi");
        }
    }
}
