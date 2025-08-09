using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class CastCategoryList_Config : IEntityTypeConfiguration<CastCategoryList>
    {
        public void Configure(EntityTypeBuilder<CastCategoryList> builder)
        {
            builder.HasKey(m => m.CAST_ID);
            builder.Property(X => X.CAST_ID).ValueGeneratedOnAdd();
        }
    }
}
