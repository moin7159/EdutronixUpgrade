using DataModel.Model.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class LoginHistory_Config : IEntityTypeConfiguration<Login_History>
    {
        public void Configure(EntityTypeBuilder<Login_History> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(X => X.Id).ValueGeneratedOnAdd();
            builder.Property(X => X.LoginDate).HasDefaultValue("01/01/2000");
            builder.Property(X => X.LoginTime).HasDefaultValue("00:00");
        }
    }
}
