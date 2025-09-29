using DataModel.Model.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Admin_MasterConfig : IEntityTypeConfiguration<Admin_Master>
    {
        public void Configure(EntityTypeBuilder<Admin_Master> builder)
        {
            builder.HasKey(m => m.ADMIN_ID);
            builder.Property(X => X.ADMIN_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.Status).HasDefaultValue("ACTIVE");
        }
    }
}
