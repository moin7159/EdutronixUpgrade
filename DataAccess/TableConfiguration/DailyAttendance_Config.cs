using DataModel.Model.RFID;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class DailyAttendance_Config : IEntityTypeConfiguration<DailyAttendance>
    {
        public void Configure(EntityTypeBuilder<DailyAttendance> builder)
        {
            builder.HasKey(X => X.Id);
            builder.Property(X => X.Id).ValueGeneratedOnAdd();
        }
    }
}
