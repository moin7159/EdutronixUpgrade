using DataModel.Model.Teacher;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Teacher_MasterConfig : IEntityTypeConfiguration<Teacher_Master>
    {
        public void Configure(EntityTypeBuilder<Teacher_Master> builder)
        {
            builder.HasKey(m => m.TEACHER_ID);
            builder.Property(X => X.TEACHER_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.Status).HasDefaultValue("ACTIVE");

            builder.HasMany(x => x.Classes).WithMany(y => y.Teachers).UsingEntity(z => z.ToTable("ClassTeacherRel"));

        }
    }
}
