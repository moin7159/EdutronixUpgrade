using DataModel.Model.RFID;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class RFIDLogs_Config : IEntityTypeConfiguration<RFIDLogs>
    {
        public void Configure(EntityTypeBuilder<RFIDLogs> builder)
        {
            builder.HasKey(X => X.Id);
            builder.Property(X => X.Id).ValueGeneratedOnAdd();
        }
    }
}
