using DataModel.Model.Professional;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Professional_MasterConfig : IEntityTypeConfiguration<Professional_Master>
    {
        public void Configure(EntityTypeBuilder<Professional_Master> builder)
        {
            builder.HasKey(m => m.PROFESSIONAL_ID);
            builder.Property(X => X.PROFESSIONAL_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.Status).HasDefaultValue("ACTIVE");

        }
    }
}
