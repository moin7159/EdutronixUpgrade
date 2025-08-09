using DataModel.Model.Lists;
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
    public class ReligionList_Config : IEntityTypeConfiguration<ReligionList>
    {
        public void Configure(EntityTypeBuilder<ReligionList> builder)
        {
            builder.HasKey(m => m.RELIGION_ID);
            builder.Property(X => X.RELIGION_ID).ValueGeneratedOnAdd();
        }
    }
}
