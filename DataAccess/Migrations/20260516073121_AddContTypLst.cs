using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddContTypLst : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "VRContents");

            migrationBuilder.AddColumn<int>(
                name: "TypeId",
                table: "VRContents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "contentTypeLists",
                columns: table => new
                {
                    ContentType_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFile = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contentTypeLists", x => x.ContentType_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contentTypeLists");

            migrationBuilder.DropColumn(
                name: "TypeId",
                table: "VRContents");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "VRContents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
