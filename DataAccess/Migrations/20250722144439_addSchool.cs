using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addSchool : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "LoginTime",
                table: "login_History",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "00:00",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "19:19");

            migrationBuilder.AlterColumn<string>(
                name: "LoginDate",
                table: "login_History",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "01/01/2000",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "18-07-2025");

            migrationBuilder.CreateTable(
                name: "class_Masters",
                columns: table => new
                {
                    CLASS_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCHOOL_ID = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ClassName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_class_Masters", x => x.CLASS_ID);
                });

            migrationBuilder.CreateTable(
                name: "code_Masters",
                columns: table => new
                {
                    CODE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LOGIN_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpiryDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_code_Masters", x => x.CODE_ID);
                });

            migrationBuilder.CreateTable(
                name: "school_Masters",
                columns: table => new
                {
                    SCHOOL_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LOGIN_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SCHOOL_CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FRANCHISE_ID = table.Column<int>(type: "int", nullable: false),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegistrationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignupDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignupYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignupFees = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Revenue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true, defaultValue: "NOTACTIVE"),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_school_Masters", x => x.SCHOOL_ID);
                });

            migrationBuilder.CreateTable(
                name: "teacher_Masters",
                columns: table => new
                {
                    TEACHER_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LOGIN_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SCHOOL_ID = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SurName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Contact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DOB = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoiningDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Qualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Salary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IDNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true, defaultValue: "ACTIVE"),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teacher_Masters", x => x.TEACHER_ID);
                });

            migrationBuilder.CreateTable(
                name: "ClassTeacherRel",
                columns: table => new
                {
                    ClassesCLASS_ID = table.Column<int>(type: "int", nullable: false),
                    TeachersTEACHER_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassTeacherRel", x => new { x.ClassesCLASS_ID, x.TeachersTEACHER_ID });
                    table.ForeignKey(
                        name: "FK_ClassTeacherRel_class_Masters_ClassesCLASS_ID",
                        column: x => x.ClassesCLASS_ID,
                        principalTable: "class_Masters",
                        principalColumn: "CLASS_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassTeacherRel_teacher_Masters_TeachersTEACHER_ID",
                        column: x => x.TeachersTEACHER_ID,
                        principalTable: "teacher_Masters",
                        principalColumn: "TEACHER_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClassTeacherRel_TeachersTEACHER_ID",
                table: "ClassTeacherRel",
                column: "TeachersTEACHER_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClassTeacherRel");

            migrationBuilder.DropTable(
                name: "code_Masters");

            migrationBuilder.DropTable(
                name: "school_Masters");

            migrationBuilder.DropTable(
                name: "class_Masters");

            migrationBuilder.DropTable(
                name: "teacher_Masters");

            migrationBuilder.AlterColumn<string>(
                name: "LoginTime",
                table: "login_History",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "19:19",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "00:00");

            migrationBuilder.AlterColumn<string>(
                name: "LoginDate",
                table: "login_History",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "18-07-2025",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "01/01/2000");
        }
    }
}
