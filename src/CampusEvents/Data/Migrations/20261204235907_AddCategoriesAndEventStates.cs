using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusEvents.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoriesAndEventStates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) the new Categories table
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            // 2) move the old text categories into the new table (so no data is lost)
            migrationBuilder.Sql(@"
                INSERT INTO Categories (Name)
                SELECT DISTINCT LTRIM(RTRIM(Category)) FROM Events
                WHERE Category IS NOT NULL AND LTRIM(RTRIM(Category)) <> '';

                IF EXISTS (SELECT 1 FROM Events WHERE Category IS NULL OR LTRIM(RTRIM(Category)) = '')
                   AND NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'General')
                    INSERT INTO Categories (Name) VALUES ('General');");

            // 3) link every event to its category
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Events",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
                UPDATE e SET e.CategoryId = c.Id
                FROM Events e
                JOIN Categories c ON c.Name = ISNULL(NULLIF(LTRIM(RTRIM(e.Category)), ''), 'General');");

            migrationBuilder.CreateIndex(
                name: "IX_Events_CategoryId",
                table: "Events",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Categories_CategoryId",
                table: "Events",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // 4) the old text column is not needed anymore
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Events");
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_Categories_CategoryId",
                table: "Events");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Events_CategoryId",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Events");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Events",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
