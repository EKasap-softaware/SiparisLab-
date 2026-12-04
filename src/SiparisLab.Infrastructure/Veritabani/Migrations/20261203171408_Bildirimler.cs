using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiparisLab.Infrastructure.Veritabani.Migrations
{
    /// <inheritdoc />
    public partial class Bildirimler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bildirimler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MusteriId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SiparisId = table.Column<Guid>(type: "uuid", nullable: false),
                    Metin = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bildirimler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_bildirimler_siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_bildirimler_MusteriId",
                table: "bildirimler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_bildirimler_SiparisId",
                table: "bildirimler",
                column: "SiparisId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bildirimler");
        }
    }
}
