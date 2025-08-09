using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class StatusList_Config : IEntityTypeConfiguration<StatusList>
    {
        public void Configure(EntityTypeBuilder<StatusList> builder)
        {
            builder.HasKey(m => m.STATUS_ID);
            builder.Property(X => X.STATUS_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.Level).HasDefaultValue(0);
        }
    }
}
