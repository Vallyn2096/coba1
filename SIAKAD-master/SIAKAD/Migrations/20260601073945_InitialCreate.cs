using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIAKAD.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KeuanganMahasiswas",
                columns: table => new
                {
                    MahasiswaId = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    ProgramStudi = table.Column<string>(type: "text", nullable: false),
                    StatusAkademik = table.Column<string>(type: "text", nullable: false),
                    NilaiUkt = table.Column<decimal>(type: "numeric", nullable: false),
                    StatusTagihan = table.Column<string>(type: "text", nullable: false),
                    RiwayatPembayaran = table.Column<List<string>>(type: "text[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeuanganMahasiswas", x => x.MahasiswaId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KeuanganMahasiswas");
        }
    }
}
