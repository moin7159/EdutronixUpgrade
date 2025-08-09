using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class GovtIDList_Config : IEntityTypeConfiguration<GovtIDList>
    {
        public void Configure(EntityTypeBuilder<GovtIDList> builder)
        {
            builder.HasKey(m => m.GOVT_ID);
            builder.Property(X => X.GOVT_ID).ValueGeneratedOnAdd();
        }
    }
}
