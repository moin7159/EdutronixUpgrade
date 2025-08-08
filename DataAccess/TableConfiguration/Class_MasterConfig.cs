using DataModel.Model.School;
using DataModel.Model.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.TableConfiguration
{
    public class Class_MasterConfig : IEntityTypeConfiguration<Class_Master>
    {
        public void Configure(EntityTypeBuilder<Class_Master> builder)
        {
            builder.HasKey(m => m.CLASS_ID);
            builder.Property(X=>X.CLASS_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.SCHOOL_ID).HasDefaultValue(0);
            

        }
    }
}
