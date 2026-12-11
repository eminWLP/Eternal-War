using EternalWar.Contracts;
using EternalWar.Core;
using Xunit;

namespace EternalWar.Core.Tests;

public sealed class SolutionSmokeTests
{
    [Fact]
    public void Contracts_and_core_assemblies_load()
    {
        Assert.Equal(ContractsAssembly.Name, typeof(ContractsAssembly).Assembly.GetName().Name);
        Assert.Equal(CoreAssembly.Name, typeof(CoreAssembly).Assembly.GetName().Name);
    }
}
