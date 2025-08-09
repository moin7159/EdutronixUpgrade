using DataAccess.TableConfiguration;
using DataModel.Model.Franchise;
using DataModel.Model.Guest;
using DataModel.Model.Lists;
using DataModel.Model.Professional;
using DataModel.Model.School;
using DataModel.Model.Student;
using DataModel.Model.Teacher;
using DataModel.Model.User;
using DataModel.Request.User;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.MSSQL_Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User_Login> user_Logins { get; set; }
        public DbSet<Login_History> login_History { get; set; }
        public DbSet<Student_Master> student_Masters { get; set; }
        public DbSet<Code_Master> code_Masters { get; set; }
        public DbSet<School_Master> school_Masters { get; set; }
        public DbSet<Teacher_Master> teacher_Masters { get; set; }
        public DbSet<Class_Master> class_Masters { get; set; }
        public DbSet<Franchise_Master> franchise_Masters { get; set; }
        public DbSet<Professional_Master> professional_Masters { get; set; }
        public DbSet<Guest_Master> guest_Masters { get; set; }
        public DbSet<StateList> stateLists { get; set; }
        public DbSet<BloodGroupList> bloodGroupLists { get; set; }
        public DbSet<NationList> nationLists { get; set; }
        public DbSet<ReligionList> religionLists { get; set; }
        public DbSet<CastCategoryList> castCategoryLists { get; set; }
        public DbSet<OccupationList> occupationLists { get; set; }
        public DbSet<GenderList> genderLists { get; set; }
        public DbSet<GovtIDList> govtIDLists { get; set; }
        public DbSet<QualificationList> qualificationLists { get; set; }
        public DbSet<StatusList> statusLists { get; set; }
        public DbSet<DesignationList> designationLists { get; set; }
        public DbSet<ProfessionList> professionLists { get; set; }


        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserLogin_Config());
            modelBuilder.ApplyConfiguration(new LoginHistory_Config());
            modelBuilder.ApplyConfiguration(new StudentMaster_Config());
            modelBuilder.ApplyConfiguration(new Code_MasterConfig());
            modelBuilder.ApplyConfiguration(new School_MasterConfig());
            modelBuilder.ApplyConfiguration(new Teacher_MasterConfig());
            modelBuilder.ApplyConfiguration(new Class_MasterConfig());
            modelBuilder.ApplyConfiguration(new Franchise_MasterConfig());
            modelBuilder.ApplyConfiguration(new Professional_MasterConfig());
            modelBuilder.ApplyConfiguration(new Guest_MasterConfig());
            modelBuilder.ApplyConfiguration(new StateList_Config());
            modelBuilder.ApplyConfiguration(new BloodGroupList_Config());
            modelBuilder.ApplyConfiguration(new NationList_Config());
            modelBuilder.ApplyConfiguration(new ReligionList_Config());
            modelBuilder.ApplyConfiguration(new CastCategoryList_Config());
            modelBuilder.ApplyConfiguration(new OccupationList_Config());
            modelBuilder.ApplyConfiguration(new GenderList_Config());
            modelBuilder.ApplyConfiguration(new GovtIDList_Config());
            modelBuilder.ApplyConfiguration(new QualificationList_Config());
            modelBuilder.ApplyConfiguration(new StatusList_Config());
            modelBuilder.ApplyConfiguration(new DesignationList_Config());
            modelBuilder.ApplyConfiguration(new ProfessionList_Config());
        }
    }
}
