using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class OccupationList_Config : IEntityTypeConfiguration<OccupationList>
    {
        public void Configure(EntityTypeBuilder<OccupationList> builder)
        {
            builder.HasKey(m => m.OCCUOATION_ID);
            builder.Property(X => X.OCCUOATION_ID).ValueGeneratedOnAdd();
        }
    }
}
