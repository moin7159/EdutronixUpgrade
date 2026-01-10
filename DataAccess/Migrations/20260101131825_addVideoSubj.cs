using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addVideoSubj : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "subject_Masters",
                columns: table => new
                {
                    SubjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subject_Masters", x => x.SubjectId);
                });

            migrationBuilder.CreateTable(
                name: "video_Masters",
                columns: table => new
                {
                    VideoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_video_Masters", x => x.VideoId);
                });

            migrationBuilder.CreateTable(
                name: "ClassSubjectRel",
                columns: table => new
                {
                    ClassesCLASS_ID = table.Column<int>(type: "int", nullable: false),
                    SubjectsSubjectId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassSubjectRel", x => new { x.ClassesCLASS_ID, x.SubjectsSubjectId });
                    table.ForeignKey(
                        name: "FK_ClassSubjectRel_class_Masters_ClassesCLASS_ID",
                        column: x => x.ClassesCLASS_ID,
                        principalTable: "class_Masters",
                        principalColumn: "CLASS_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassSubjectRel_subject_Masters_SubjectsSubjectId",
                        column: x => x.SubjectsSubjectId,
                        principalTable: "subject_Masters",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LevelSubjRel",
                columns: table => new
                {
                    LevelsLEVEL_ID = table.Column<int>(type: "int", nullable: false),
                    SubjectsSubjectId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LevelSubjRel", x => new { x.LevelsLEVEL_ID, x.SubjectsSubjectId });
                    table.ForeignKey(
                        name: "FK_LevelSubjRel_level_Masters_LevelsLEVEL_ID",
                        column: x => x.LevelsLEVEL_ID,
                        principalTable: "level_Masters",
                        principalColumn: "LEVEL_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LevelSubjRel_subject_Masters_SubjectsSubjectId",
                        column: x => x.SubjectsSubjectId,
                        principalTable: "subject_Masters",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassVideoRel",
                columns: table => new
                {
                    ClassesCLASS_ID = table.Column<int>(type: "int", nullable: false),
                    VideosVideoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassVideoRel", x => new { x.ClassesCLASS_ID, x.VideosVideoId });
                    table.ForeignKey(
                        name: "FK_ClassVideoRel_class_Masters_ClassesCLASS_ID",
                        column: x => x.ClassesCLASS_ID,
                        principalTable: "class_Masters",
                        principalColumn: "CLASS_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassVideoRel_video_Masters_VideosVideoId",
                        column: x => x.VideosVideoId,
                        principalTable: "video_Masters",
                        principalColumn: "VideoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubjectVideoRel",
                columns: table => new
                {
                    SubjectsSubjectId = table.Column<int>(type: "int", nullable: false),
                    VideosVideoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectVideoRel", x => new { x.SubjectsSubjectId, x.VideosVideoId });
                    table.ForeignKey(
                        name: "FK_SubjectVideoRel_subject_Masters_SubjectsSubjectId",
                        column: x => x.SubjectsSubjectId,
                        principalTable: "subject_Masters",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubjectVideoRel_video_Masters_VideosVideoId",
                        column: x => x.VideosVideoId,
                        principalTable: "video_Masters",
                        principalColumn: "VideoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_class_Masters_LEVEL_ID",
                table: "class_Masters",
                column: "LEVEL_ID");

            migrationBuilder.CreateIndex(
                name: "IX_ClassSubjectRel_SubjectsSubjectId",
                table: "ClassSubjectRel",
                column: "SubjectsSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassVideoRel_VideosVideoId",
                table: "ClassVideoRel",
                column: "VideosVideoId");

            migrationBuilder.CreateIndex(
                name: "IX_LevelSubjRel_SubjectsSubjectId",
                table: "LevelSubjRel",
                column: "SubjectsSubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectVideoRel_VideosVideoId",
                table: "SubjectVideoRel",
                column: "VideosVideoId");

            migrationBuilder.AddForeignKey(
                name: "FK_class_Masters_level_Masters_LEVEL_ID",
                table: "class_Masters",
                column: "LEVEL_ID",
                principalTable: "level_Masters",
                principalColumn: "LEVEL_ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_class_Masters_level_Masters_LEVEL_ID",
                table: "class_Masters");

            migrationBuilder.DropTable(
                name: "ClassSubjectRel");

            migrationBuilder.DropTable(
                name: "ClassVideoRel");

            migrationBuilder.DropTable(
                name: "LevelSubjRel");

            migrationBuilder.DropTable(
                name: "SubjectVideoRel");

            migrationBuilder.DropTable(
                name: "subject_Masters");

            migrationBuilder.DropTable(
                name: "video_Masters");

            migrationBuilder.DropIndex(
                name: "IX_class_Masters_LEVEL_ID",
                table: "class_Masters");
        }
    }
}
