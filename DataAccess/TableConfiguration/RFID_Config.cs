using DataModel.Model.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class RFID_Config : IEntityTypeConfiguration<RFIDUser>
    {
        public void Configure(EntityTypeBuilder<RFIDUser> builder)
        {
            builder.HasKey(X => X.Id);
            builder.Property(X => X.Id).ValueGeneratedOnAdd();
        }
    }
}
