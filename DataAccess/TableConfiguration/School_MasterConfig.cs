using DataModel.Model.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class School_MasterConfig : IEntityTypeConfiguration<School_Master>
    {
        public void Configure(EntityTypeBuilder<School_Master> builder)
        {
            builder.HasKey(m => m.SCHOOL_ID);
            builder.Property(X => X.SCHOOL_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.Status).HasDefaultValue("NOTACTIVE");

        }
    }
}
