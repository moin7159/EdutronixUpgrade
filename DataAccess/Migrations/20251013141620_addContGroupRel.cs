using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addContGroupRel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupContentRel",
                columns: table => new
                {
                    VRContentsVRContentId = table.Column<int>(type: "int", nullable: false),
                    VRGroupsGroupId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupContentRel", x => new { x.VRContentsVRContentId, x.VRGroupsGroupId });
                    table.ForeignKey(
                        name: "FK_GroupContentRel_VRContents_VRContentsVRContentId",
                        column: x => x.VRContentsVRContentId,
                        principalTable: "VRContents",
                        principalColumn: "VRContentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupContentRel_VRGroups_VRGroupsGroupId",
                        column: x => x.VRGroupsGroupId,
                        principalTable: "VRGroups",
                        principalColumn: "GroupId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupContentRel_VRGroupsGroupId",
                table: "GroupContentRel",
                column: "VRGroupsGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupContentRel");
        }
    }
}
