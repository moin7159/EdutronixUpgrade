using DataAccess.MSSQL_Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ApplicationDbContextModelTests
{
    [Fact]
    public void Model_ContainsConfiguredEntitiesWithPrimaryKeys()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=EdutronixTests;Username=test;Password=test")
            .Options;
        using var context = new ApplicationDbContext(options);

        var entityTypes = context.Model.GetEntityTypes().ToArray();

        Assert.True(entityTypes.Length >= 40);
        Assert.All(entityTypes, entityType => Assert.NotNull(entityType.FindPrimaryKey()));
    }
}
