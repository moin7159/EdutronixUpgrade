using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261130093917_InitialPostgres : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "admin_Masters",
            columns: table => new
            {
                ADMIN_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true, defaultValue: "ACTIVE"),
                Photo = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_admin_Masters", x => x.ADMIN_ID);
            });

        migrationBuilder.CreateTable(
            name: "attendanceSessions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                InTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                OutTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DurationMinutes = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_attendanceSessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "bloodGroupLists",
            columns: table => new
            {
                BG_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                BloodGroupName = table.Column<string>(type: "text", nullable: false),
                BloodGroupCode = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_bloodGroupLists", x => x.BG_ID);
            });

        migrationBuilder.CreateTable(
            name: "castCategoryLists",
            columns: table => new
            {
                CAST_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CastCategoryName = table.Column<string>(type: "text", nullable: false),
                CastCategoryCode = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_castCategoryLists", x => x.CAST_ID);
            });

        migrationBuilder.CreateTable(
            name: "code_Masters",
            columns: table => new
            {
                CODE_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                CodeName = table.Column<string>(type: "text", nullable: true),
                Role = table.Column<string>(type: "text", nullable: true),
                CreatedDate = table.Column<string>(type: "text", nullable: true),
                ExpiryDate = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true),
                CreatedBy = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_code_Masters", x => x.CODE_ID);
            });

        migrationBuilder.CreateTable(
            name: "contentTypeLists",
            columns: table => new
            {
                ContentType_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ContentType = table.Column<string>(type: "text", nullable: false),
                IsFile = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_contentTypeLists", x => x.ContentType_ID);
            });

        migrationBuilder.CreateTable(
            name: "dailyAttendances",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                AttendanceDate = table.Column<DateOnly>(type: "date", nullable: false),
                FirstInTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                LastOutTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                TotalMinutes = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_dailyAttendances", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "designationLists",
            columns: table => new
            {
                DESIGNATION_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                DESIGNATION_NAME = table.Column<string>(type: "text", nullable: false),
                Level = table.Column<int>(type: "integer", nullable: false, defaultValue: 0)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_designationLists", x => x.DESIGNATION_ID);
            });

        migrationBuilder.CreateTable(
            name: "device_Masters",
            columns: table => new
            {
                DeviceId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UniqueId = table.Column<Guid>(type: "uuid", nullable: false),
                UserName = table.Column<string>(type: "text", nullable: false),
                Password = table.Column<string>(type: "text", nullable: false),
                SCHOOL_ID = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Manufacturar = table.Column<string>(type: "text", nullable: false),
                Model = table.Column<string>(type: "text", nullable: false),
                SerialNumber = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                LastSeen = table.Column<string>(type: "text", nullable: false),
                Token = table.Column<string>(type: "text", nullable: false),
                ClientId = table.Column<string>(type: "text", nullable: false),
                IsAssigned = table.Column<bool>(type: "boolean", nullable: false),
                IsOnline = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_device_Masters", x => x.DeviceId);
            });

        migrationBuilder.CreateTable(
            name: "employees",
            columns: table => new
            {
                EMPLOYEE_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                FirstName = table.Column<string>(type: "text", nullable: true),
                MiddleName = table.Column<string>(type: "text", nullable: true),
                SurName = table.Column<string>(type: "text", nullable: true),
                Gender = table.Column<string>(type: "text", nullable: true),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                State = table.Column<string>(type: "text", nullable: true),
                Pin = table.Column<string>(type: "text", nullable: true),
                Contact = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "text", nullable: true),
                DOB = table.Column<string>(type: "text", nullable: true),
                JoiningDate = table.Column<string>(type: "text", nullable: true),
                Qualification = table.Column<string>(type: "text", nullable: true),
                Designation = table.Column<string>(type: "text", nullable: true),
                Salary = table.Column<string>(type: "text", nullable: true),
                IDNo = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true),
                Photo = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_employees", x => x.EMPLOYEE_ID);
            });

        migrationBuilder.CreateTable(
            name: "franchise_Masters",
            columns: table => new
            {
                FRANCHISE_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                FRANCHISE_CODE = table.Column<string>(type: "text", nullable: false),
                FranchiseName = table.Column<string>(type: "text", nullable: true),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                State = table.Column<string>(type: "text", nullable: true),
                Pin = table.Column<string>(type: "text", nullable: true),
                ContactPerson = table.Column<string>(type: "text", nullable: true),
                RegistrationNo = table.Column<string>(type: "text", nullable: true),
                ContactNo = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "text", nullable: true),
                SignupDate = table.Column<string>(type: "text", nullable: true),
                SignupYear = table.Column<string>(type: "text", nullable: true),
                SignupFees = table.Column<string>(type: "text", nullable: true),
                Website = table.Column<string>(type: "text", nullable: true),
                Revenue = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true, defaultValue: "NOTACTIVE"),
                Logo = table.Column<string>(type: "text", nullable: true),
                Serise = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_franchise_Masters", x => x.FRANCHISE_ID);
            });

        migrationBuilder.CreateTable(
            name: "genderLists",
            columns: table => new
            {
                GENDER_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GenderName = table.Column<string>(type: "text", nullable: false),
                GenderCode = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_genderLists", x => x.GENDER_ID);
            });

        migrationBuilder.CreateTable(
            name: "govtIDLists",
            columns: table => new
            {
                GOVT_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GovtIDName = table.Column<string>(type: "text", nullable: false),
                GovtIDCode = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_govtIDLists", x => x.GOVT_ID);
            });

        migrationBuilder.CreateTable(
            name: "guest_Masters",
            columns: table => new
            {
                GUEST_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                FirstName = table.Column<string>(type: "text", nullable: true),
                MiddleName = table.Column<string>(type: "text", nullable: true),
                SurName = table.Column<string>(type: "text", nullable: true),
                Gender = table.Column<string>(type: "text", nullable: true),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                State = table.Column<string>(type: "text", nullable: true),
                Pin = table.Column<string>(type: "text", nullable: true),
                Contact = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "text", nullable: true),
                DOB = table.Column<string>(type: "text", nullable: true),
                Qualification = table.Column<string>(type: "text", nullable: true),
                Profession = table.Column<string>(type: "text", nullable: true),
                RegDate = table.Column<string>(type: "text", nullable: true),
                Designation = table.Column<string>(type: "text", nullable: true),
                Organization = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true, defaultValue: "ACTIVE"),
                Photo = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_guest_Masters", x => x.GUEST_ID);
            });

        migrationBuilder.CreateTable(
            name: "level_Masters",
            columns: table => new
            {
                LEVEL_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LevelName = table.Column<string>(type: "text", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_level_Masters", x => x.LEVEL_ID);
            });

        migrationBuilder.CreateTable(
            name: "login_History",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                USER_ID = table.Column<string>(type: "text", nullable: false),
                LoginDate = table.Column<string>(type: "text", nullable: false, defaultValue: "01/01/2000"),
                LoginTime = table.Column<string>(type: "text", nullable: false, defaultValue: "00:00"),
                LogoutDate = table.Column<string>(type: "text", nullable: false),
                LogoutTime = table.Column<string>(type: "text", nullable: false),
                Plaform = table.Column<string>(type: "text", nullable: false),
                Browser = table.Column<string>(type: "text", nullable: false),
                RequestIp = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_login_History", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "nationLists",
            columns: table => new
            {
                NATION_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                NationName = table.Column<string>(type: "text", nullable: false),
                NationCode = table.Column<string>(type: "text", nullable: false),
                ISDCode = table.Column<string>(type: "text", nullable: false),
                UTCTimezone = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_nationLists", x => x.NATION_ID);
            });

        migrationBuilder.CreateTable(
            name: "occupationLists",
            columns: table => new
            {
                OCCUOATION_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                OccupationName = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_occupationLists", x => x.OCCUOATION_ID);
            });

        migrationBuilder.CreateTable(
            name: "professional_Masters",
            columns: table => new
            {
                PROFESSIONAL_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                FirstName = table.Column<string>(type: "text", nullable: true),
                MiddleName = table.Column<string>(type: "text", nullable: true),
                SurName = table.Column<string>(type: "text", nullable: true),
                Gender = table.Column<string>(type: "text", nullable: true),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                State = table.Column<string>(type: "text", nullable: true),
                Pin = table.Column<string>(type: "text", nullable: true),
                Contact = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "text", nullable: true),
                DOB = table.Column<string>(type: "text", nullable: true),
                Qualification = table.Column<string>(type: "text", nullable: true),
                Profession = table.Column<string>(type: "text", nullable: true),
                RegDate = table.Column<string>(type: "text", nullable: true),
                Designation = table.Column<string>(type: "text", nullable: true),
                Organization = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true, defaultValue: "ACTIVE"),
                Photo = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_professional_Masters", x => x.PROFESSIONAL_ID);
            });

        migrationBuilder.CreateTable(
            name: "professionLists",
            columns: table => new
            {
                PROF_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Profession = table.Column<string>(type: "text", nullable: false),
                ProfessionCode = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_professionLists", x => x.PROF_ID);
            });

        migrationBuilder.CreateTable(
            name: "qualificationLists",
            columns: table => new
            {
                QUALI_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Qualification = table.Column<string>(type: "text", nullable: false),
                QualificationCode = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_qualificationLists", x => x.QUALI_ID);
            });

        migrationBuilder.CreateTable(
            name: "religionLists",
            columns: table => new
            {
                RELIGION_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ReligionName = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_religionLists", x => x.RELIGION_ID);
            });

        migrationBuilder.CreateTable(
            name: "rfidDevices",
            columns: table => new
            {
                DeviceId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                UniqueID = table.Column<string>(type: "text", nullable: false),
                ClientId = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Board = table.Column<string>(type: "text", nullable: false),
                UserName = table.Column<string>(type: "text", nullable: false),
                Password = table.Column<string>(type: "text", nullable: false),
                Enabled = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_rfidDevices", x => x.DeviceId);
            });

        migrationBuilder.CreateTable(
            name: "rFIDLogs",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                UserRFID = table.Column<int>(type: "integer", nullable: false),
                DeviceId = table.Column<int>(type: "integer", nullable: false),
                ScanTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_rFIDLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "rfids",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                USER_ID = table.Column<string>(type: "text", nullable: false),
                RF_ID = table.Column<string>(type: "text", nullable: false),
                Access_level = table.Column<int>(type: "integer", nullable: false),
                AddedBy = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_rfids", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "school_Masters",
            columns: table => new
            {
                SCHOOL_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                SCHOOL_CODE = table.Column<string>(type: "text", nullable: false),
                FRANCHISE_ID = table.Column<int>(type: "integer", nullable: false),
                SchoolName = table.Column<string>(type: "text", nullable: false),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                State = table.Column<string>(type: "text", nullable: true),
                Pin = table.Column<string>(type: "text", nullable: true),
                ContactPerson = table.Column<string>(type: "text", nullable: true),
                ContactNo = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "text", nullable: false),
                RegistrationNo = table.Column<string>(type: "text", nullable: true),
                SignupDate = table.Column<string>(type: "text", nullable: true),
                SignupYear = table.Column<string>(type: "text", nullable: true),
                SignupFees = table.Column<string>(type: "text", nullable: true),
                Website = table.Column<string>(type: "text", nullable: true),
                Revenue = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true, defaultValue: "NOTACTIVE"),
                Logo = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_school_Masters", x => x.SCHOOL_ID);
            });

        migrationBuilder.CreateTable(
            name: "sessions_Masters",
            columns: table => new
            {
                SESSIONS_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                SCHOOL_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                CLASS_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                LEVEL_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                RollNo = table.Column<string>(type: "text", nullable: true),
                AcademicYear = table.Column<string>(type: "text", nullable: true),
                AdmissionDate = table.Column<string>(type: "text", nullable: true),
                EndDate = table.Column<string>(type: "text", nullable: true),
                Fees = table.Column<string>(type: "text", nullable: true),
                Result = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sessions_Masters", x => x.SESSIONS_ID);
            });

        migrationBuilder.CreateTable(
            name: "stateLists",
            columns: table => new
            {
                STATE_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                StateName = table.Column<string>(type: "text", nullable: false),
                StateCode = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stateLists", x => x.STATE_ID);
            });

        migrationBuilder.CreateTable(
            name: "statusLists",
            columns: table => new
            {
                STATUS_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                STATUS = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Level = table.Column<int>(type: "integer", nullable: false, defaultValue: 0)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_statusLists", x => x.STATUS_ID);
            });

        migrationBuilder.CreateTable(
            name: "student_Masters",
            columns: table => new
            {
                STUDENT_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                SCHOOL_ID = table.Column<int>(type: "integer", nullable: false),
                CLASS_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                DIVISION_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                SESSION_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                FirstName = table.Column<string>(type: "text", nullable: true),
                FatherName = table.Column<string>(type: "text", nullable: true),
                MotherName = table.Column<string>(type: "text", nullable: true),
                SurName = table.Column<string>(type: "text", nullable: true),
                Gender = table.Column<string>(type: "text", nullable: true),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                State = table.Column<string>(type: "text", nullable: true),
                Pin = table.Column<string>(type: "text", nullable: true),
                DOB = table.Column<string>(type: "text", nullable: true),
                BloodGroup = table.Column<string>(type: "text", nullable: true),
                IDNo = table.Column<string>(type: "text", nullable: true),
                BirthPlace = table.Column<string>(type: "text", nullable: true),
                Nationality = table.Column<string>(type: "text", nullable: true),
                Religion = table.Column<string>(type: "text", nullable: true),
                CastCatagory = table.Column<string>(type: "text", nullable: true),
                Cast = table.Column<string>(type: "text", nullable: true),
                MotherTongue = table.Column<string>(type: "text", nullable: true),
                AdmissionDate = table.Column<string>(type: "text", nullable: true),
                Contact = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true, defaultValue: "NEW"),
                Photo = table.Column<string>(type: "text", nullable: true),
                Height = table.Column<string>(type: "text", nullable: true),
                Weight = table.Column<string>(type: "text", nullable: true),
                Remarks = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_student_Masters", x => x.STUDENT_ID);
            });

        migrationBuilder.CreateTable(
            name: "studentActivations",
            columns: table => new
            {
                REQUEST_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                STUDENT_LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                SESSIONS_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                CLASS_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                ReqBy_ID = table.Column<Guid>(type: "uuid", nullable: false),
                ReqOn = table.Column<string>(type: "text", nullable: true),
                ActionBy_ID = table.Column<Guid>(type: "uuid", nullable: true),
                ActionOn = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true),
                Comment = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_studentActivations", x => x.REQUEST_ID);
            });

        migrationBuilder.CreateTable(
            name: "subject_Masters",
            columns: table => new
            {
                SubjectId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SubjectName = table.Column<string>(type: "text", nullable: true),
                GroupName = table.Column<string>(type: "text", nullable: true),
                Image = table.Column<string>(type: "text", nullable: true),
                Path = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_subject_Masters", x => x.SubjectId);
            });

        migrationBuilder.CreateTable(
            name: "teacher_Masters",
            columns: table => new
            {
                TEACHER_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                SCHOOL_ID = table.Column<int>(type: "integer", nullable: false),
                FirstName = table.Column<string>(type: "text", nullable: true),
                MiddleName = table.Column<string>(type: "text", nullable: true),
                SurName = table.Column<string>(type: "text", nullable: true),
                Gender = table.Column<string>(type: "text", nullable: true),
                Address = table.Column<string>(type: "text", nullable: true),
                City = table.Column<string>(type: "text", nullable: true),
                State = table.Column<string>(type: "text", nullable: true),
                Pin = table.Column<string>(type: "text", nullable: true),
                Contact = table.Column<string>(type: "text", nullable: true),
                Email = table.Column<string>(type: "text", nullable: true),
                DOB = table.Column<string>(type: "text", nullable: true),
                JoiningDate = table.Column<string>(type: "text", nullable: true),
                Qualification = table.Column<string>(type: "text", nullable: true),
                Designation = table.Column<string>(type: "text", nullable: true),
                Salary = table.Column<string>(type: "text", nullable: true),
                IDNo = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true, defaultValue: "ACTIVE"),
                Photo = table.Column<string>(type: "text", nullable: true),
                VRMode = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_teacher_Masters", x => x.TEACHER_ID);
            });

        migrationBuilder.CreateTable(
            name: "teacherActivations",
            columns: table => new
            {
                REQUEST_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TEACHER_LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                ReqBy_ID = table.Column<Guid>(type: "uuid", nullable: false),
                ReqOn = table.Column<string>(type: "text", nullable: true),
                ActionBy_ID = table.Column<Guid>(type: "uuid", nullable: true),
                ActionOn = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: true),
                Comment = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_teacherActivations", x => x.REQUEST_ID);
            });

        migrationBuilder.CreateTable(
            name: "user_Logins",
            columns: table => new
            {
                USER_ID = table.Column<string>(type: "text", nullable: false),
                LOGIN_ID = table.Column<Guid>(type: "uuid", nullable: false),
                EMAIL = table.Column<string>(type: "text", nullable: false),
                CONTACT = table.Column<string>(type: "text", nullable: false),
                PASSWORD = table.Column<string>(type: "text", nullable: true),
                MOBILE_VERIFIED = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                STATUS = table.Column<string>(type: "text", nullable: true, defaultValue: "NOTACTIVE"),
                ROLE = table.Column<string>(type: "text", nullable: true),
                TOKEN = table.Column<string>(type: "text", nullable: true),
                CHANGE_PASSWORD = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_user_Logins", x => x.USER_ID);
            });

        migrationBuilder.CreateTable(
            name: "video_Masters",
            columns: table => new
            {
                VideoId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Title = table.Column<string>(type: "text", nullable: false),
                GroupName = table.Column<string>(type: "text", nullable: false),
                Image = table.Column<string>(type: "text", nullable: true),
                Path = table.Column<string>(type: "text", nullable: false),
                VRContentId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_video_Masters", x => x.VideoId);
            });

        migrationBuilder.CreateTable(
            name: "VRContents",
            columns: table => new
            {
                VRContentId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GroupName = table.Column<string>(type: "text", nullable: true),
                TestSerise = table.Column<string>(type: "text", nullable: true),
                Title = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Image = table.Column<string>(type: "text", nullable: true),
                Path = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: false),
                TypeId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VRContents", x => x.VRContentId);
            });

        migrationBuilder.CreateTable(
            name: "VRGroups",
            columns: table => new
            {
                GroupId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CreatedByTEACHER_ID = table.Column<Guid>(type: "uuid", nullable: false),
                GroupName = table.Column<string>(type: "text", nullable: false),
                StartDate = table.Column<string>(type: "text", nullable: false),
                StartTime = table.Column<string>(type: "text", nullable: false),
                EndTDate = table.Column<string>(type: "text", nullable: false),
                EndTime = table.Column<string>(type: "text", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VRGroups", x => x.GroupId);
            });

        migrationBuilder.CreateTable(
            name: "VRSessions",
            columns: table => new
            {
                SessionId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                DeviceId = table.Column<int>(type: "integer", nullable: false),
                STUDENT_ID = table.Column<Guid>(type: "uuid", nullable: false),
                TEACHER_ID = table.Column<Guid>(type: "uuid", nullable: false),
                StartDate = table.Column<string>(type: "text", nullable: false),
                StartTime = table.Column<string>(type: "text", nullable: false),
                EndTDate = table.Column<string>(type: "text", nullable: false),
                EndTime = table.Column<string>(type: "text", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VRSessions", x => x.SessionId);
            });

        migrationBuilder.CreateTable(
            name: "class_Masters",
            columns: table => new
            {
                CLASS_ID = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SCHOOL_ID = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                LEVEL_ID = table.Column<int>(type: "integer", nullable: false),
                ClassName = table.Column<string>(type: "text", nullable: true),
                GroupName = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_class_Masters", x => x.CLASS_ID);
                table.ForeignKey(
                    name: "FK_class_Masters_level_Masters_LEVEL_ID",
                    column: x => x.LEVEL_ID,
                    principalTable: "level_Masters",
                    principalColumn: "LEVEL_ID",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LevelSubjRel",
            columns: table => new
            {
                LevelsLEVEL_ID = table.Column<int>(type: "integer", nullable: false),
                SubjectsSubjectId = table.Column<int>(type: "integer", nullable: false)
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
            name: "SubjectVideoRel",
            columns: table => new
            {
                SubjectsSubjectId = table.Column<int>(type: "integer", nullable: false),
                VideosVideoId = table.Column<int>(type: "integer", nullable: false)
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

        migrationBuilder.CreateTable(
            name: "VRContSubRel",
            columns: table => new
            {
                SubjectsSubjectId = table.Column<int>(type: "integer", nullable: false),
                VRContentsVRContentId = table.Column<int>(type: "integer", nullable: false)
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

        migrationBuilder.CreateTable(
            name: "GroupContentRel",
            columns: table => new
            {
                VRContentsVRContentId = table.Column<int>(type: "integer", nullable: false),
                VRGroupsGroupId = table.Column<int>(type: "integer", nullable: false)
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

        migrationBuilder.CreateTable(
            name: "SessionContentRel",
            columns: table => new
            {
                VRContentsVRContentId = table.Column<int>(type: "integer", nullable: false),
                VRSessionsSessionId = table.Column<int>(type: "integer", nullable: false)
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

        migrationBuilder.CreateTable(
            name: "SessionGroupRel",
            columns: table => new
            {
                VRGroupsGroupId = table.Column<int>(type: "integer", nullable: false),
                VRSessionsSessionId = table.Column<int>(type: "integer", nullable: false)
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

        migrationBuilder.CreateTable(
            name: "ClassSubjectRel",
            columns: table => new
            {
                ClassesCLASS_ID = table.Column<int>(type: "integer", nullable: false),
                SubjectsSubjectId = table.Column<int>(type: "integer", nullable: false)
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
            name: "ClassTeacherRel",
            columns: table => new
            {
                ClassesCLASS_ID = table.Column<int>(type: "integer", nullable: false),
                TeachersTEACHER_ID = table.Column<int>(type: "integer", nullable: false)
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

        migrationBuilder.CreateTable(
            name: "ClassVideoRel",
            columns: table => new
            {
                ClassesCLASS_ID = table.Column<int>(type: "integer", nullable: false),
                VideosVideoId = table.Column<int>(type: "integer", nullable: false)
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
            name: "VRContClsRel",
            columns: table => new
            {
                ClassesCLASS_ID = table.Column<int>(type: "integer", nullable: false),
                VRContentsVRContentId = table.Column<int>(type: "integer", nullable: false)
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

        migrationBuilder.CreateIndex(
            name: "IX_class_Masters_LEVEL_ID",
            table: "class_Masters",
            column: "LEVEL_ID");

        migrationBuilder.CreateIndex(
            name: "IX_ClassSubjectRel_SubjectsSubjectId",
            table: "ClassSubjectRel",
            column: "SubjectsSubjectId");

        migrationBuilder.CreateIndex(
            name: "IX_ClassTeacherRel_TeachersTEACHER_ID",
            table: "ClassTeacherRel",
            column: "TeachersTEACHER_ID");

        migrationBuilder.CreateIndex(
            name: "IX_ClassVideoRel_VideosVideoId",
            table: "ClassVideoRel",
            column: "VideosVideoId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupContentRel_VRGroupsGroupId",
            table: "GroupContentRel",
            column: "VRGroupsGroupId");

        migrationBuilder.CreateIndex(
            name: "IX_LevelSubjRel_SubjectsSubjectId",
            table: "LevelSubjRel",
            column: "SubjectsSubjectId");

        migrationBuilder.CreateIndex(
            name: "IX_SessionContentRel_VRSessionsSessionId",
            table: "SessionContentRel",
            column: "VRSessionsSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_SessionGroupRel_VRSessionsSessionId",
            table: "SessionGroupRel",
            column: "VRSessionsSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_SubjectVideoRel_VideosVideoId",
            table: "SubjectVideoRel",
            column: "VideosVideoId");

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
            name: "admin_Masters");

        migrationBuilder.DropTable(
            name: "attendanceSessions");

        migrationBuilder.DropTable(
            name: "bloodGroupLists");

        migrationBuilder.DropTable(
            name: "castCategoryLists");

        migrationBuilder.DropTable(
            name: "ClassSubjectRel");

        migrationBuilder.DropTable(
            name: "ClassTeacherRel");

        migrationBuilder.DropTable(
            name: "ClassVideoRel");

        migrationBuilder.DropTable(
            name: "code_Masters");

        migrationBuilder.DropTable(
            name: "contentTypeLists");

        migrationBuilder.DropTable(
            name: "dailyAttendances");

        migrationBuilder.DropTable(
            name: "designationLists");

        migrationBuilder.DropTable(
            name: "device_Masters");

        migrationBuilder.DropTable(
            name: "employees");

        migrationBuilder.DropTable(
            name: "franchise_Masters");

        migrationBuilder.DropTable(
            name: "genderLists");

        migrationBuilder.DropTable(
            name: "govtIDLists");

        migrationBuilder.DropTable(
            name: "GroupContentRel");

        migrationBuilder.DropTable(
            name: "guest_Masters");

        migrationBuilder.DropTable(
            name: "LevelSubjRel");

        migrationBuilder.DropTable(
            name: "login_History");

        migrationBuilder.DropTable(
            name: "nationLists");

        migrationBuilder.DropTable(
            name: "occupationLists");

        migrationBuilder.DropTable(
            name: "professional_Masters");

        migrationBuilder.DropTable(
            name: "professionLists");

        migrationBuilder.DropTable(
            name: "qualificationLists");

        migrationBuilder.DropTable(
            name: "religionLists");

        migrationBuilder.DropTable(
            name: "rfidDevices");

        migrationBuilder.DropTable(
            name: "rFIDLogs");

        migrationBuilder.DropTable(
            name: "rfids");

        migrationBuilder.DropTable(
            name: "school_Masters");

        migrationBuilder.DropTable(
            name: "SessionContentRel");

        migrationBuilder.DropTable(
            name: "SessionGroupRel");

        migrationBuilder.DropTable(
            name: "sessions_Masters");

        migrationBuilder.DropTable(
            name: "stateLists");

        migrationBuilder.DropTable(
            name: "statusLists");

        migrationBuilder.DropTable(
            name: "student_Masters");

        migrationBuilder.DropTable(
            name: "studentActivations");

        migrationBuilder.DropTable(
            name: "SubjectVideoRel");

        migrationBuilder.DropTable(
            name: "teacherActivations");

        migrationBuilder.DropTable(
            name: "user_Logins");

        migrationBuilder.DropTable(
            name: "VRContClsRel");

        migrationBuilder.DropTable(
            name: "VRContSubRel");

        migrationBuilder.DropTable(
            name: "teacher_Masters");

        migrationBuilder.DropTable(
            name: "VRGroups");

        migrationBuilder.DropTable(
            name: "VRSessions");

        migrationBuilder.DropTable(
            name: "video_Masters");

        migrationBuilder.DropTable(
            name: "class_Masters");

        migrationBuilder.DropTable(
            name: "VRContents");

        migrationBuilder.DropTable(
            name: "subject_Masters");

        migrationBuilder.DropTable(
            name: "level_Masters");
    }
}
