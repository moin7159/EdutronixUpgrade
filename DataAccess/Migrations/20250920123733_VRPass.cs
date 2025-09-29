using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class VRPass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SessionId",
                table: "device_Masters",
                newName: "Password");

            migrationBuilder.AddColumn<string>(
                name: "ClientId",
                table: "device_Masters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "device_Masters");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "device_Masters",
                newName: "SessionId");
        }
    }
}
