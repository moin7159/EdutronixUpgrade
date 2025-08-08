using DataModel.Model.Guest;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Guest_MasterConfig : IEntityTypeConfiguration<Guest_Master>
    {
        public void Configure(EntityTypeBuilder<Guest_Master> builder)
        {
            builder.HasKey(m => m.GUEST_ID);
            builder.Property(X => X.GUEST_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.Status).HasDefaultValue("ACTIVE");

        }
    }
}
