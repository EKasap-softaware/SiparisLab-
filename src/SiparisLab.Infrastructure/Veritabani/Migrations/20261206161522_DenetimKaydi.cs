using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiparisLab.Infrastructure.Veritabani.Migrations
{
    /// <inheritdoc />
    public partial class DenetimKaydi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "denetim_kayitlari",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    KullaniciAdi = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Islem = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Varlik = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    VarlikId = table.Column<Guid>(type: "uuid", nullable: false),
                    Ozet = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_denetim_kayitlari", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_denetim_kayitlari_Tarih",
                table: "denetim_kayitlari",
                column: "Tarih");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "denetim_kayitlari");
        }
    }
}
