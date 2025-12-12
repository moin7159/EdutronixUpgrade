using DataModel.DTO.Request.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Code_MasterConfig : IEntityTypeConfiguration<Code_Master>
    {
        public void Configure(EntityTypeBuilder<Code_Master> builder)
        {
            builder.HasKey(m => m.CODE_ID);
            builder.Property(X => X.CODE_ID).ValueGeneratedOnAdd();

        }
    }
}
