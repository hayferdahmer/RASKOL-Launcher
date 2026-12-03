using Xunit;

namespace Raskol.Launcher.Domain.Tests;

public sealed class ArchitectureBoundaryTests
{
    [Fact]
    public void DomainAssembly_HasExpectedName()
    {
        Assert.Equal("Raskol.Launcher.Domain", typeof(Raskol.Launcher.Domain.DomainAssemblyMarker).Assembly.GetName().Name);
    }
}
