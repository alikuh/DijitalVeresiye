using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DijitalVeresiye.Migrations
{
    /// <inheritdoc />
    public partial class HesapHareketineUrunEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "HesapHareketi",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "HesapHareketi",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
