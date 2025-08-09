using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class GenderList_Config : IEntityTypeConfiguration<GenderList>
    {
        public void Configure(EntityTypeBuilder<GenderList> builder)
        {
            builder.HasKey(m => m.GENDER_ID);
            builder.Property(X => X.GENDER_ID).ValueGeneratedOnAdd();
        }
    }
}
