using DataModel.Model.VRDevice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class VRGroupConfig : IEntityTypeConfiguration<VRGroup>
    {
        public void Configure(EntityTypeBuilder<VRGroup> builder)
        {
            builder.HasKey(m => m.GroupId);
            builder.Property(X => X.GroupId).ValueGeneratedOnAdd();
            builder.HasMany(x => x.VRSessions).WithMany(y => y.VRGroups).UsingEntity(z => z.ToTable("SessionGroupRel"));
            builder.HasMany(x => x.VRContents).WithMany(y => y.VRGroups).UsingEntity(z => z.ToTable("GroupContentRel"));
        }
    }
}
