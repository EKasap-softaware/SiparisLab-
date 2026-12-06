using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiparisLab.Infrastructure.Veritabani.Migrations
{
    /// <inheritdoc />
    public partial class BildirimAliciId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MusteriId",
                table: "bildirimler",
                newName: "AliciId");

            migrationBuilder.RenameIndex(
                name: "IX_bildirimler_MusteriId",
                table: "bildirimler",
                newName: "IX_bildirimler_AliciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AliciId",
                table: "bildirimler",
                newName: "MusteriId");

            migrationBuilder.RenameIndex(
                name: "IX_bildirimler_AliciId",
                table: "bildirimler",
                newName: "IX_bildirimler_MusteriId");
        }
    }
}
