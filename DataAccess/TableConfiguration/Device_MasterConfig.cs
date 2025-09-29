using DataModel.Model.VRDevice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Device_MasterConfig : IEntityTypeConfiguration<Device_Master>
    {
        public void Configure(EntityTypeBuilder<Device_Master> builder)
        {
            builder.HasKey(m => m.DeviceId);
            builder.Property(X => X.DeviceId).ValueGeneratedOnAdd();
        }
    }
}
