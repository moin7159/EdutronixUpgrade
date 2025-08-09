using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class BloodGroupList_Config : IEntityTypeConfiguration<BloodGroupList>
    {
        public void Configure(EntityTypeBuilder<BloodGroupList> builder)
        {
            builder.HasKey(m => m.BG_ID);
            builder.Property(X => X.BG_ID).ValueGeneratedOnAdd();
        }
    }
}
