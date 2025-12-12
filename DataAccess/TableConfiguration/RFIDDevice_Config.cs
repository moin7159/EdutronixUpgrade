using DataModel.Model.RFID;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class RFIDDevice_Config : IEntityTypeConfiguration<RFIDDevice>
    {
        public void Configure(EntityTypeBuilder<RFIDDevice> builder)
        {
            builder.HasKey(X => X.DeviceId);
            builder.Property(X => X.DeviceId).ValueGeneratedOnAdd();
        }
    }
}
