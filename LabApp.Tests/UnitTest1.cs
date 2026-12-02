using LabApp;
using Xunit;

namespace LabApp.Tests;
public class UnitTest1
{
    [Fact]
    public void TestHello()
    {
        Assert.Equal("Hello CI/CD!", Greeting.Hello());
    }
}