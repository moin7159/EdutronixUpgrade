using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    class DesignationList_Config : IEntityTypeConfiguration<DesignationList>
    {
        public void Configure(EntityTypeBuilder<DesignationList> builder)
        {
            builder.HasKey(m => m.DESIGNATION_ID);
            builder.Property(x => x.DESIGNATION_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.Level).HasDefaultValue(0);
        }
    }
}
