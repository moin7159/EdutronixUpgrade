using DataModel.Model.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Video_MasterConfig : IEntityTypeConfiguration<Video_Master>
    {
        public void Configure(EntityTypeBuilder<Video_Master> builder)
        {
            builder.HasKey(m => m.VideoId);
            builder.Property(X => X.VideoId).ValueGeneratedOnAdd();
        }
    }
}
