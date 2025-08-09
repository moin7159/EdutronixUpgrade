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
    public class QualificationList_Config : IEntityTypeConfiguration<QualificationList>
    {
        public void Configure(EntityTypeBuilder<QualificationList> builder)
        {
            builder.HasKey(m => m.QUALI_ID);
            builder.Property(X => X.QUALI_ID).ValueGeneratedOnAdd();
        }
    }
}
