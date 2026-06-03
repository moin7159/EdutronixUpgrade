
using DataModel.Model.Lists;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class ContentTypeList_Config : IEntityTypeConfiguration<ContentTypeList>
    {
        public void Configure(EntityTypeBuilder<ContentTypeList> builder)
        {
            builder.HasKey(m => m.ContentType_ID);
            builder.Property(X => X.ContentType_ID).ValueGeneratedOnAdd();
        }
    }
}
