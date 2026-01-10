using DataModel.Model.School;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Level_MasterConfig : IEntityTypeConfiguration<Level_Master>
    {
        public void Configure(EntityTypeBuilder<Level_Master> builder)
        {
            builder.HasKey(m => m.LEVEL_ID);
            builder.Property(X => X.LEVEL_ID).ValueGeneratedOnAdd();

            builder.HasMany(x => x.Subjects).WithMany(y => y.Levels).UsingEntity(z => z.ToTable("LevelSubjRel"));
        }
    }
}
