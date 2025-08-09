using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class ProfessionList_Config : IEntityTypeConfiguration<ProfessionList>
    {
        public void Configure(EntityTypeBuilder<ProfessionList> builder)
        {
            builder.HasKey(m => m.PROF_ID);
            builder.Property(X => X.PROF_ID).ValueGeneratedOnAdd();
        }
    }
}
