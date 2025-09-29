using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class VR : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "device_Masters",
                columns: table => new
                {
                    DeviceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCHOOL_ID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastSeen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeviceToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAssigned = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_device_Masters", x => x.DeviceId);
                });

            migrationBuilder.CreateTable(
                name: "VRContents",
                columns: table => new
                {
                    VRContentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CLASS_ID = table.Column<int>(type: "int", nullable: false),
                    LEVEL_ID = table.Column<int>(type: "int", nullable: false),
                    SUBJECT_ID = table.Column<int>(type: "int", nullable: false),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestSerise = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VRContents", x => x.VRContentId);
                });

            migrationBuilder.CreateTable(
                name: "VRSessions",
                columns: table => new
                {
                    SessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    STUDENT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TEACHER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndTDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VRSessions", x => x.SessionId);
                });

            migrationBuilder.CreateTable(
                name: "SessionContentRel",
                columns: table => new
                {
                    VRContentsVRContentId = table.Column<int>(type: "int", nullable: false),
                    VRSessionsSessionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionContentRel", x => new { x.VRContentsVRContentId, x.VRSessionsSessionId });
                    table.ForeignKey(
                        name: "FK_SessionContentRel_VRContents_VRContentsVRContentId",
                        column: x => x.VRContentsVRContentId,
                        principalTable: "VRContents",
                        principalColumn: "VRContentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SessionContentRel_VRSessions_VRSessionsSessionId",
                        column: x => x.VRSessionsSessionId,
                        principalTable: "VRSessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SessionContentRel_VRSessionsSessionId",
                table: "SessionContentRel",
                column: "VRSessionsSessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "device_Masters");

            migrationBuilder.DropTable(
                name: "SessionContentRel");

            migrationBuilder.DropTable(
                name: "VRContents");

            migrationBuilder.DropTable(
                name: "VRSessions");
        }
    }
}
