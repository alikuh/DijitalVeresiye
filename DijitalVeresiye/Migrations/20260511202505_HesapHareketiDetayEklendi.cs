using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DijitalVeresiye.Migrations
{
    /// <inheritdoc />
    public partial class HesapHareketiDetayEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HesapHareketi_Urun_UrunFkId",
                table: "HesapHareketi");

            migrationBuilder.DropIndex(
                name: "IX_HesapHareketi_UrunFkId",
                table: "HesapHareketi");

            migrationBuilder.DropColumn(
                name: "Adet",
                table: "HesapHareketi");

            migrationBuilder.DropColumn(
                name: "UrunFkId",
                table: "HesapHareketi");

            migrationBuilder.CreateTable(
                name: "HesapHareketiDetay",
                columns: table => new
                {
                    HesapHareketiDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HesapHareketiFkId = table.Column<int>(type: "int", nullable: false),
                    UrunFkId = table.Column<int>(type: "int", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ToplamFiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HesapHareketiDetay", x => x.HesapHareketiDetayId);
                    table.ForeignKey(
                        name: "FK_HesapHareketiDetay_HesapHareketi_HesapHareketiFkId",
                        column: x => x.HesapHareketiFkId,
                        principalTable: "HesapHareketi",
                        principalColumn: "HesapHareketId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HesapHareketiDetay_Urun_UrunFkId",
                        column: x => x.UrunFkId,
                        principalTable: "Urun",
                        principalColumn: "UrunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HesapHareketiDetay_HesapHareketiFkId",
                table: "HesapHareketiDetay",
                column: "HesapHareketiFkId");

            migrationBuilder.CreateIndex(
                name: "IX_HesapHareketiDetay_UrunFkId",
                table: "HesapHareketiDetay",
                column: "UrunFkId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HesapHareketiDetay");

            migrationBuilder.AddColumn<int>(
                name: "Adet",
                table: "HesapHareketi",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UrunFkId",
                table: "HesapHareketi",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HesapHareketi_UrunFkId",
                table: "HesapHareketi",
                column: "UrunFkId");

            migrationBuilder.AddForeignKey(
                name: "FK_HesapHareketi_Urun_UrunFkId",
                table: "HesapHareketi",
                column: "UrunFkId",
                principalTable: "Urun",
                principalColumn: "UrunId");
        }
    }
}
