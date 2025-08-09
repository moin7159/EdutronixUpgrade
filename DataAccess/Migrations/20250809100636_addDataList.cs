using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addDataList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bloodGroupLists",
                columns: table => new
                {
                    BG_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BloodGroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BloodGroupCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bloodGroupLists", x => x.BG_ID);
                });

            migrationBuilder.CreateTable(
                name: "castCategoryLists",
                columns: table => new
                {
                    CAST_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CastCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CastCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_castCategoryLists", x => x.CAST_ID);
                });

            migrationBuilder.CreateTable(
                name: "designationLists",
                columns: table => new
                {
                    DESIGNATION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DESIGNATION_NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_designationLists", x => x.DESIGNATION_ID);
                });

            migrationBuilder.CreateTable(
                name: "genderLists",
                columns: table => new
                {
                    GENDER_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenderCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_genderLists", x => x.GENDER_ID);
                });

            migrationBuilder.CreateTable(
                name: "govtIDLists",
                columns: table => new
                {
                    GOVT_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GovtIDName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GovtIDCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_govtIDLists", x => x.GOVT_ID);
                });

            migrationBuilder.CreateTable(
                name: "nationLists",
                columns: table => new
                {
                    NATION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NationCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ISDCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UTCTimezone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nationLists", x => x.NATION_ID);
                });

            migrationBuilder.CreateTable(
                name: "occupationLists",
                columns: table => new
                {
                    OCCUOATION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OccupationName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_occupationLists", x => x.OCCUOATION_ID);
                });

            migrationBuilder.CreateTable(
                name: "qualificationLists",
                columns: table => new
                {
                    QUALI_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Qualification = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QualificationCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_qualificationLists", x => x.QUALI_ID);
                });

            migrationBuilder.CreateTable(
                name: "religionLists",
                columns: table => new
                {
                    RELIGION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReligionName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_religionLists", x => x.RELIGION_ID);
                });

            migrationBuilder.CreateTable(
                name: "stateLists",
                columns: table => new
                {
                    STATE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StateCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stateLists", x => x.STATE_ID);
                });

            migrationBuilder.CreateTable(
                name: "statusLists",
                columns: table => new
                {
                    STATUS_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    STATUS = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statusLists", x => x.STATUS_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bloodGroupLists");

            migrationBuilder.DropTable(
                name: "castCategoryLists");

            migrationBuilder.DropTable(
                name: "designationLists");

            migrationBuilder.DropTable(
                name: "genderLists");

            migrationBuilder.DropTable(
                name: "govtIDLists");

            migrationBuilder.DropTable(
                name: "nationLists");

            migrationBuilder.DropTable(
                name: "occupationLists");

            migrationBuilder.DropTable(
                name: "qualificationLists");

            migrationBuilder.DropTable(
                name: "religionLists");

            migrationBuilder.DropTable(
                name: "stateLists");

            migrationBuilder.DropTable(
                name: "statusLists");
        }
    }
}
