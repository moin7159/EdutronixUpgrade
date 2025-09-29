using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "admin_Masters",
                columns: table => new
                {
                    ADMIN_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LOGIN_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true, defaultValue: "ACTIVE"),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admin_Masters", x => x.ADMIN_ID);
                });

            migrationBuilder.CreateTable(
                name: "sessions_Masters",
                columns: table => new
                {
                    SESSIONS_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LOGIN_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SCHOOL_ID = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CLASS_ID = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    LEVEL_ID = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    RollNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcademicYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdmissionDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fees = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Result = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sessions_Masters", x => x.SESSIONS_ID);
                });

            migrationBuilder.CreateTable(
                name: "studentActivations",
                columns: table => new
                {
                    REQUEST_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    STUDENT_LOGIN_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SESSIONS_ID = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CLASS_ID = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ReqBy_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReqOn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionBy_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActionOn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studentActivations", x => x.REQUEST_ID);
                });

            migrationBuilder.CreateTable(
                name: "teacherActivations",
                columns: table => new
                {
                    REQUEST_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TEACHER_LOGIN_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReqBy_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReqOn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionBy_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActionOn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teacherActivations", x => x.REQUEST_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admin_Masters");

            migrationBuilder.DropTable(
                name: "sessions_Masters");

            migrationBuilder.DropTable(
                name: "studentActivations");

            migrationBuilder.DropTable(
                name: "teacherActivations");
        }
    }
}
