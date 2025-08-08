using DataModel.Model.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class UserLogin_Config : IEntityTypeConfiguration<User_Login>
    {
        public void Configure(EntityTypeBuilder<User_Login> builder)
        {
            builder.HasKey(X => X.USER_ID);
            builder.Property(X => X.USER_ID).ValueGeneratedOnAdd();
            builder.Property(X => X.MOBILE_VERIFIED).HasDefaultValue(false);
            builder.Property(X => X.STATUS).HasDefaultValue("NOTACTIVE");
            builder.Property(X => X.CHANGE_PASSWORD).HasDefaultValue(true);
        }
    }
}
