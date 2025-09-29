using DataModel.Model.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.TableConfiguration
{
    public class StudentActivationRequest_Config:IEntityTypeConfiguration<StudentActivationRequest>
    {
        public void Configure(EntityTypeBuilder<StudentActivationRequest> builder)
        {
            builder.HasKey(m => m.REQUEST_ID);
            builder.Property(X => X.REQUEST_ID).ValueGeneratedOnAdd();
            builder.Property(x => x.SESSIONS_ID).HasDefaultValue(0);
            builder.Property(x => x.CLASS_ID).HasDefaultValue(0);
        }
    }
    
    }
