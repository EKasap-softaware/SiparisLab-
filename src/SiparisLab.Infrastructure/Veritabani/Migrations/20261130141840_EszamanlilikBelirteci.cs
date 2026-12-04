using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiparisLab.Infrastructure.Veritabani.Migrations
{
    /// <inheritdoc />
    public partial class EszamanlilikBelirteci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "siparisler",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "xmin",
                table: "siparisler");
        }
    }
}
