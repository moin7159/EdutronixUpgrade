using DataModel.Model.VRDevice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class VRSessionConfig : IEntityTypeConfiguration<VRSession>
    {
        public void Configure(EntityTypeBuilder<VRSession> builder)
        {
            builder.HasKey(m => m.SessionId);
            builder.Property(X => X.SessionId).ValueGeneratedOnAdd();
            builder.HasMany(x => x.VRContents).WithMany(y => y.VRSessions).UsingEntity(z => z.ToTable("SessionContentRel"));
        }
    }
}
