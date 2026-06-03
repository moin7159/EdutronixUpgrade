using DataModel.Model.VRDevice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class VRContentConfig : IEntityTypeConfiguration<VRContent>
    {
        public void Configure(EntityTypeBuilder<VRContent> builder)
        {
            builder.HasKey(m => m.VRContentId);
            builder.Property(X => X.VRContentId).ValueGeneratedOnAdd();
            builder.HasMany(x => x.Classes).WithMany(y => y.VRContents).UsingEntity(z => z.ToTable("VRContClsRel"));
            builder.HasMany(x => x.Subjects).WithMany(y => y.VRContents).UsingEntity(z => z.ToTable("VRContSubRel"));
        }
    }
}
