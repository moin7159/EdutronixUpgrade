using DataModel.Model.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Class_MasterConfig : IEntityTypeConfiguration<Class_Master>
    {
        public void Configure(EntityTypeBuilder<Class_Master> builder)
        {
            builder.HasKey(m => m.CLASS_ID);
            builder.Property(X => X.CLASS_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.SCHOOL_ID).HasDefaultValue(0);

            builder.HasOne(c => c.Level).WithMany(l => l.Classes).HasForeignKey(c => c.LEVEL_ID);

            builder.HasMany(c => c.Subjects).WithMany(s => s.Classes).UsingEntity(j => j.ToTable("ClassSubjectRel"));
            builder.HasMany(c => c.Videos).WithMany(v => v.Classes).UsingEntity(j => j.ToTable("ClassVideoRel"));
        }
    }
}
