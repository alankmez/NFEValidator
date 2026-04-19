using NetArchTest.Rules;
using FluentAssertions;

namespace NFEValidator.ArchitectureTests;

public class DependencyInjectionTests : BaseTest
{
    [Fact]
    public void Application_ShouldHaveDependencyInjectionClass()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .HaveName("DependencyInjection")
            .GetTypes();

        result.Should().NotBeEmpty();
    }

    [Fact]
    public void Infrastructure_ShouldHaveDependencyInjectionClass()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .HaveName("DependencyInjection")
            .GetTypes();

        result.Should().NotBeEmpty();
    }

    [Fact]
    public void Worker_ShouldHaveDependencyInjectionClass()
    {
        var result = Types.InAssembly(PresentationAssembly)
            .That()
            .HaveName("DependencyInjection")
            .GetTypes();

        result.Should().NotBeEmpty();
    }

    [Fact]
    public void DependencyInjection_ClassesShouldBeStatic()
    {
        var applicationResult = Types.InAssembly(ApplicationAssembly)
            .That()
            .HaveName("DependencyInjection")
            .Should()
            .BeStatic()
            .GetResult();

        var infrastructureResult = Types.InAssembly(InfrastructureAssembly)
            .That()
            .HaveName("DependencyInjection")
            .Should()
            .BeStatic()
            .GetResult();

        var workerResult = Types.InAssembly(PresentationAssembly)
            .That()
            .HaveName("DependencyInjection")
            .Should()
            .BeStatic()
            .GetResult();

        applicationResult.IsSuccessful.Should().BeTrue();
        infrastructureResult.IsSuccessful.Should().BeTrue();
        workerResult.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void DependencyInjection_ClassesShouldBePublic()
    {
        var applicationResult = Types.InAssembly(ApplicationAssembly)
            .That()
            .HaveName("DependencyInjection")
            .Should()
            .BePublic()
            .GetResult();

        var infrastructureResult = Types.InAssembly(InfrastructureAssembly)
            .That()
            .HaveName("DependencyInjection")
            .Should()
            .BePublic()
            .GetResult();

        var workerResult = Types.InAssembly(PresentationAssembly)
            .That()
            .HaveName("DependencyInjection")
            .Should()
            .BePublic()
            .GetResult();

        applicationResult.IsSuccessful.Should().BeTrue();
        infrastructureResult.IsSuccessful.Should().BeTrue();
        workerResult.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotHaveDependencyInjectionClass()
    {
        var result = Types.InAssembly(DomainAssembly)
            .That()
            .HaveName("DependencyInjection")
            .GetTypes();

        result.Should().BeEmpty();
    }
}
