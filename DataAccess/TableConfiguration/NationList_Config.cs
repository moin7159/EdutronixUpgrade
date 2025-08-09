using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class NationList_Config : IEntityTypeConfiguration<NationList>
    {
        public void Configure(EntityTypeBuilder<NationList> builder)
        {
            builder.HasKey(m => m.NATION_ID);
            builder.Property(X => X.NATION_ID).ValueGeneratedOnAdd();
        }
    }
}
