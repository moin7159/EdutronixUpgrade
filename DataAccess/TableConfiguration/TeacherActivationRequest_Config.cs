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
    public class TeacherActivationRequest_Config : IEntityTypeConfiguration<TeacherActivationRequest>
    {
        public void Configure(EntityTypeBuilder<TeacherActivationRequest> builder)
        {
            builder.HasKey(m => m.REQUEST_ID);
            builder.Property(X => X.REQUEST_ID).ValueGeneratedOnAdd();
        }
    }
    
    }
