using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DijitalVeresiye.Migrations
{
    /// <inheritdoc />
    public partial class VeritabaniKurulumu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IslemTipi",
                columns: table => new
                {
                    IslemTipiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IslemTipiAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IslemTipi", x => x.IslemTipiId);
                });

            migrationBuilder.CreateTable(
                name: "Kategori",
                columns: table => new
                {
                    KategoriId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KategoriAciklama = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategori", x => x.KategoriId);
                });

            migrationBuilder.CreateTable(
                name: "Kullanici",
                columns: table => new
                {
                    KullaniciId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KullaniciSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KullaniciTelefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KullaniciSifre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanici", x => x.KullaniciId);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    RolId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RolAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.RolId);
                });

            migrationBuilder.CreateTable(
                name: "Urun",
                columns: table => new
                {
                    UrunId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrunBirimFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KategoriFkId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urun", x => x.UrunId);
                    table.ForeignKey(
                        name: "FK_Urun_Kategori_KategoriFkId",
                        column: x => x.KategoriFkId,
                        principalTable: "Kategori",
                        principalColumn: "KategoriId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HesapHareketi",
                columns: table => new
                {
                    HesapHareketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriKullaniciFkId = table.Column<int>(type: "int", nullable: false),
                    KasiyerKullaniciFkId = table.Column<int>(type: "int", nullable: false),
                    IslemTutari = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IslemTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IslemTipiFkId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HesapHareketi", x => x.HesapHareketId);
                    table.ForeignKey(
                        name: "FK_HesapHareketi_IslemTipi_IslemTipiFkId",
                        column: x => x.IslemTipiFkId,
                        principalTable: "IslemTipi",
                        principalColumn: "IslemTipiId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HesapHareketi_Kullanici_KasiyerKullaniciFkId",
                        column: x => x.KasiyerKullaniciFkId,
                        principalTable: "Kullanici",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HesapHareketi_Kullanici_MusteriKullaniciFkId",
                        column: x => x.MusteriKullaniciFkId,
                        principalTable: "Kullanici",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KullaniciRolleri",
                columns: table => new
                {
                    KullaniciRollerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciFkId = table.Column<int>(type: "int", nullable: false),
                    RolFkId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciRolleri", x => x.KullaniciRollerId);
                    table.ForeignKey(
                        name: "FK_KullaniciRolleri_Kullanici_KullaniciFkId",
                        column: x => x.KullaniciFkId,
                        principalTable: "Kullanici",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KullaniciRolleri_Rol_RolFkId",
                        column: x => x.RolFkId,
                        principalTable: "Rol",
                        principalColumn: "RolId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HesapHareketi_IslemTipiFkId",
                table: "HesapHareketi",
                column: "IslemTipiFkId");

            migrationBuilder.CreateIndex(
                name: "IX_HesapHareketi_KasiyerKullaniciFkId",
                table: "HesapHareketi",
                column: "KasiyerKullaniciFkId");

            migrationBuilder.CreateIndex(
                name: "IX_HesapHareketi_MusteriKullaniciFkId",
                table: "HesapHareketi",
                column: "MusteriKullaniciFkId");

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciRolleri_KullaniciFkId",
                table: "KullaniciRolleri",
                column: "KullaniciFkId");

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciRolleri_RolFkId",
                table: "KullaniciRolleri",
                column: "RolFkId");

            migrationBuilder.CreateIndex(
                name: "IX_Urun_KategoriFkId",
                table: "Urun",
                column: "KategoriFkId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HesapHareketi");

            migrationBuilder.DropTable(
                name: "KullaniciRolleri");

            migrationBuilder.DropTable(
                name: "Urun");

            migrationBuilder.DropTable(
                name: "IslemTipi");

            migrationBuilder.DropTable(
                name: "Kullanici");

            migrationBuilder.DropTable(
                name: "Rol");

            migrationBuilder.DropTable(
                name: "Kategori");
        }
    }
}
