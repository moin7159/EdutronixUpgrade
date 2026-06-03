using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdtVRContTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CLASS_ID",
                table: "VRContents");

            migrationBuilder.DropColumn(
                name: "LEVEL_ID",
                table: "VRContents");

            migrationBuilder.DropColumn(
                name: "SUBJECT_ID",
                table: "VRContents");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "VRContents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "VRContClsRel",
                columns: table => new
                {
                    ClassesCLASS_ID = table.Column<int>(type: "int", nullable: false),
                    VRContentsVRContentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VRContClsRel", x => new { x.ClassesCLASS_ID, x.VRContentsVRContentId });
                    table.ForeignKey(
                        name: "FK_VRContClsRel_VRContents_VRContentsVRContentId",
                        column: x => x.VRContentsVRContentId,
                        principalTable: "VRContents",
                        principalColumn: "VRContentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VRContClsRel_class_Masters_ClassesCLASS_ID",
                        column: x => x.ClassesCLASS_ID,
                        principalTable: "class_Masters",
                        principalColumn: "CLASS_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VRContSubRel",
                columns: table => new
                {
                    SubjectsSubjectId = table.Column<int>(type: "int", nullable: false),
                    VRContentsVRContentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VRContSubRel", x => new { x.SubjectsSubjectId, x.VRContentsVRContentId });
                    table.ForeignKey(
                        name: "FK_VRContSubRel_VRContents_VRContentsVRContentId",
                        column: x => x.VRContentsVRContentId,
                        principalTable: "VRContents",
                        principalColumn: "VRContentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VRContSubRel_subject_Masters_SubjectsSubjectId",
                        column: x => x.SubjectsSubjectId,
                        principalTable: "subject_Masters",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VRContClsRel_VRContentsVRContentId",
                table: "VRContClsRel",
                column: "VRContentsVRContentId");

            migrationBuilder.CreateIndex(
                name: "IX_VRContSubRel_VRContentsVRContentId",
                table: "VRContSubRel",
                column: "VRContentsVRContentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VRContClsRel");

            migrationBuilder.DropTable(
                name: "VRContSubRel");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "VRContents");

            migrationBuilder.AddColumn<int>(
                name: "CLASS_ID",
                table: "VRContents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LEVEL_ID",
                table: "VRContents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SUBJECT_ID",
                table: "VRContents",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
