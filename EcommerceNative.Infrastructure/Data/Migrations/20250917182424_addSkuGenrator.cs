using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcommerceNative.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class addSkuGenrator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "shared");

            migrationBuilder.CreateSequence<int>(
                name: "SkuSequence",
                schema: "shared");

            migrationBuilder.AlterColumn<string>(
                name: "Sku",
                table: "Products",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                defaultValueSql: "'PRD-' + FORMAT(NEXT VALUE FOR shared.SkuSequence, '00000')",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropSequence(
                name: "SkuSequence",
                schema: "shared");

            migrationBuilder.AlterColumn<string>(
                name: "Sku",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldDefaultValueSql: "'PRD-' + FORMAT(NEXT VALUE FOR shared.SkuSequence, '00000')");
        }
    }
}
