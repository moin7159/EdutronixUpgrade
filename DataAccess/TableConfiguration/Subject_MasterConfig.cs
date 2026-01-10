using DataModel.Model.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Subject_MasterConfig : IEntityTypeConfiguration<Subject_Master>
    {
        public void Configure(EntityTypeBuilder<Subject_Master> builder)
        {
            builder.HasKey(m => m.SubjectId);
            builder.Property(X => X.SubjectId).ValueGeneratedOnAdd();

            builder.HasMany(s => s.Videos).WithMany(v => v.Subjects).UsingEntity(j => j.ToTable("SubjectVideoRel"));
        }
    }
}
