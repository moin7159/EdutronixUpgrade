using DataModel.Model.Student;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class StudentMaster_Config : IEntityTypeConfiguration<Student_Master>
    {
        public void Configure(EntityTypeBuilder<Student_Master> builder)
        {
            builder.HasKey(m => m.STUDENT_ID);
            builder.Property(X => X.STUDENT_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.CLASS_ID).HasDefaultValue(0);
            builder.Property(x => x.DIVISION_ID).HasDefaultValue(0);
            builder.Property(x => x.SESSION_ID).HasDefaultValue(0);
            builder.Property(x => x.Status).HasDefaultValue("NEW");

        }
    }
}
