using DataModel.Model.Student;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Sessions_MasterConfig : IEntityTypeConfiguration<Sessions_Master>
    {
        public void Configure(EntityTypeBuilder<Sessions_Master> builder)
        {
            builder.HasKey(m => m.SESSIONS_ID);
            builder.Property(X => X.SESSIONS_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.SCHOOL_ID).HasDefaultValue(0);
            builder.Property(x => x.CLASS_ID).HasDefaultValue(0);
            builder.Property(x => x.LEVEL_ID).HasDefaultValue(0);
        }
    }
}
