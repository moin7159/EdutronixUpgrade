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
    public class StateList_Config : IEntityTypeConfiguration<StateList>
    {
        public void Configure(EntityTypeBuilder<StateList> builder)
        {
            builder.HasKey(m => m.STATE_ID);
            builder.Property(X => X.STATE_ID).ValueGeneratedOnAdd();
        }
    }
}
