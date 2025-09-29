using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class VRGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VRGroups",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByTEACHER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndTDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VRGroups", x => x.GroupId);
                });

            migrationBuilder.CreateTable(
                name: "SessionGroupRel",
                columns: table => new
                {
                    VRGroupsGroupId = table.Column<int>(type: "int", nullable: false),
                    VRSessionsSessionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionGroupRel", x => new { x.VRGroupsGroupId, x.VRSessionsSessionId });
                    table.ForeignKey(
                        name: "FK_SessionGroupRel_VRGroups_VRGroupsGroupId",
                        column: x => x.VRGroupsGroupId,
                        principalTable: "VRGroups",
                        principalColumn: "GroupId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SessionGroupRel_VRSessions_VRSessionsSessionId",
                        column: x => x.VRSessionsSessionId,
                        principalTable: "VRSessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SessionGroupRel_VRSessionsSessionId",
                table: "SessionGroupRel",
                column: "VRSessionsSessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SessionGroupRel");

            migrationBuilder.DropTable(
                name: "VRGroups");
        }
    }
}
