using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiparisLab.Infrastructure.Veritabani.Migrations
{
    /// <inheritdoc />
    public partial class PersonelYonetimi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tur",
                table: "outbox_mesajlari",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SiparisId",
                table: "bildirimler",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "IzinTalebiId",
                table: "bildirimler",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "departmanlar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departmanlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "personeller",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    AdSoyad = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DepartmanId = table.Column<Guid>(type: "uuid", nullable: false),
                    Unvan = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IseGirisTarihi = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_personeller", x => x.Id);
                    table.ForeignKey(
                        name: "FK_personeller_AspNetUsers_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_personeller_departmanlar_DepartmanId",
                        column: x => x.DepartmanId,
                        principalTable: "departmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "izin_talepleri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonelId = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    PersonelAdi = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Baslangic = table.Column<DateOnly>(type: "date", nullable: false),
                    Bitis = table.Column<DateOnly>(type: "date", nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_izin_talepleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_izin_talepleri_personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "7d6f4a8e-0c2b-4e5a-9f1d-3b8c2a6e1f03", "7d6f4a8e-0c2b-4e5a-9f1d-3b8c2a6e1f03", "Personel", "PERSONEL" });

            migrationBuilder.CreateIndex(
                name: "IX_bildirimler_IzinTalebiId",
                table: "bildirimler",
                column: "IzinTalebiId");

            migrationBuilder.CreateIndex(
                name: "IX_departmanlar_Ad",
                table: "departmanlar",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_izin_talepleri_KullaniciId",
                table: "izin_talepleri",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_izin_talepleri_PersonelId",
                table: "izin_talepleri",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_personeller_DepartmanId",
                table: "personeller",
                column: "DepartmanId");

            migrationBuilder.CreateIndex(
                name: "IX_personeller_KullaniciId",
                table: "personeller",
                column: "KullaniciId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_bildirimler_izin_talepleri_IzinTalebiId",
                table: "bildirimler",
                column: "IzinTalebiId",
                principalTable: "izin_talepleri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bildirimler_izin_talepleri_IzinTalebiId",
                table: "bildirimler");

            migrationBuilder.DropTable(
                name: "izin_talepleri");

            migrationBuilder.DropTable(
                name: "personeller");

            migrationBuilder.DropTable(
                name: "departmanlar");

            migrationBuilder.DropIndex(
                name: "IX_bildirimler_IzinTalebiId",
                table: "bildirimler");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7d6f4a8e-0c2b-4e5a-9f1d-3b8c2a6e1f03");

            migrationBuilder.DropColumn(
                name: "Tur",
                table: "outbox_mesajlari");

            migrationBuilder.DropColumn(
                name: "IzinTalebiId",
                table: "bildirimler");

            migrationBuilder.AlterColumn<Guid>(
                name: "SiparisId",
                table: "bildirimler",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
