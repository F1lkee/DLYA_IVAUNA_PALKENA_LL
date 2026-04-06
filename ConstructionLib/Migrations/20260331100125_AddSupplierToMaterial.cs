using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConstructionLib.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierToMaterial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "Materials",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MaterialSuppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ContactPerson = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialSuppliers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MaterialSuppliers",
                columns: new[] { "Id", "Address", "ContactPerson", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, null, "Иванов И.И.", "info@stroysnab.ru", "ООО СтройСнаб", "+7 (495) 123-45-67" },
                    { 2, null, "Петров П.П.", "petrov@mail.ru", "ИП Петров", "+7 (916) 234-56-78" },
                    { 3, null, "Сидоров С.С.", "sales@metalltorg.ru", "ООО МеталлТорг", "+7 (495) 345-67-89" },
                    { 4, null, "Козлов К.К.", "info@betonservice.ru", "ЗАО БетонСервис", "+7 (495) 456-78-90" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Materials_SupplierId",
                table: "Materials",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_Materials_MaterialSuppliers_SupplierId",
                table: "Materials",
                column: "SupplierId",
                principalTable: "MaterialSuppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Materials_MaterialSuppliers_SupplierId",
                table: "Materials");

            migrationBuilder.DropTable(
                name: "MaterialSuppliers");

            migrationBuilder.DropIndex(
                name: "IX_Materials_SupplierId",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "Materials");
        }
    }
}
