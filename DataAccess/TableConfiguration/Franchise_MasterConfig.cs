using DataModel.Model.Franchise;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Franchise_MasterConfig : IEntityTypeConfiguration<Franchise_Master>
    {
        public void Configure(EntityTypeBuilder<Franchise_Master> builder)
        {
            builder.HasKey(m => m.FRANCHISE_ID);
            builder.Property(X => X.FRANCHISE_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.Status).HasDefaultValue("NOTACTIVE");

        }
    }
}
