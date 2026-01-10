using DataModel.Model.RFID;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class AttendanceSession_Config : IEntityTypeConfiguration<AttendanceSession>
    {
        public void Configure(EntityTypeBuilder<AttendanceSession> builder)
        {
            builder.HasKey(X => X.Id);
            builder.Property(X => X.Id).ValueGeneratedOnAdd();
        }
    }
}
