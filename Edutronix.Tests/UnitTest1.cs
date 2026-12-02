using Xunit;

namespace Edutronix.Tests;

public class UnitTest1
{
    [Fact]
    public void Add_Test()
    {
        // Arrange
        int a = 2;
        int b = 3;

        // Act
        int result = a + b;

        // Assert
        Assert.Equal(5, result);
    }
}