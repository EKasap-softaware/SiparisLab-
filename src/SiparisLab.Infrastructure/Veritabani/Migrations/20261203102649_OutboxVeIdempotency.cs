using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiparisLab.Infrastructure.Veritabani.Migrations
{
    /// <inheritdoc />
    public partial class OutboxVeIdempotency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "islenen_mesajlar",
                columns: table => new
                {
                    Anahtar = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_islenen_mesajlar", x => x.Anahtar);
                });

            migrationBuilder.CreateTable(
                name: "outbox_mesajlari",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Icerik = table.Column<string>(type: "text", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GonderilmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DenemeSayisi = table.Column<int>(type: "integer", nullable: false),
                    SonHata = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_outbox_mesajlari", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_outbox_mesajlari_GonderilmeTarihi_OlusturmaTarihi",
                table: "outbox_mesajlari",
                columns: new[] { "GonderilmeTarihi", "OlusturmaTarihi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "islenen_mesajlar");

            migrationBuilder.DropTable(
                name: "outbox_mesajlari");
        }
    }
}
