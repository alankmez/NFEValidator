using FluentAssertions;
using NetArchTest.Rules;

namespace NFEValidator.ArchitectureTests;

public class DomainTests : BaseTest
{
    [Fact]
    public void DomainEntities_ShouldBeInEntitiesNamespace()
    {
        var result = Types.InAssembly(DomainAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Domain.Entities")
            .Should()
            .BeClasses()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void DomainLayer_ShouldNotDependOnSystemTextJson()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOn("System.Text.Json")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void DomainLayer_ShouldNotDependOnMicrosoftExtensions()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOn("Microsoft.Extensions")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void DomainLayer_ShouldNotHaveInterfaces()
    {
        var interfaces = Types.InAssembly(DomainAssembly)
            .That()
            .AreInterfaces()
            .GetTypes();

        interfaces.Should().BeEmpty();
    }
}
