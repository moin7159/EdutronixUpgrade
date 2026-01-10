using DataModel.Model.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.TableConfiguration
{
    public class Employee_Config : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(m => m.EMPLOYEE_ID);
            builder.Property(X => X.EMPLOYEE_ID).ValueGeneratedOnAdd();

        }
    }
}
