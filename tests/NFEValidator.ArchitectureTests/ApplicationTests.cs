using FluentAssertions;
using NetArchTest.Rules;
using NFEValidator.Application.Abstractions.Messaging;

namespace NFEValidator.ArchitectureTests;

public class ApplicationTests : BaseTest
{
    [Fact]
    public void CommandHandlers_ShouldBeInternal()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ImplementInterface(typeof(ICommandHandler<>))
            .Should()
            .NotBePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Commands_ShouldBeRecords()
    {
        var commands = Types.InAssembly(ApplicationAssembly)
            .That()
            .ImplementInterface(typeof(ICommand))
            .GetTypes();

        foreach (var command in commands)
        {
            command.IsValueType.Should().BeFalse();
            command.IsClass.Should().BeTrue();
        }
    }

    [Fact]
    public void AbstractionsInterfaces_ShouldBeInAbstractionsNamespace()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .AreInterfaces()
            .And()
            .DoNotHaveName("AssemblyInfo")
            .Should()
            .ResideInNamespaceStartingWith("NFEValidator.Application.Abstractions")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Validators_ShouldBeInternal()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Application.ProcessBatch.Validators")
            .Should()
            .NotBePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void CommandHandlers_ShouldBeSealed()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ImplementInterface(typeof(ICommandHandler<>))
            .Should()
            .BeSealed()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Processors_ShouldBeInternal()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Application.ProcessBatch")
            .And()
            .HaveNameEndingWith("Processor")
            .Should()
            .NotBePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_ShouldHaveAbstractionsFolder()
    {
        var abstractionInterfaces = Types.InAssembly(ApplicationAssembly)
            .That()
            .ResideInNamespaceStartingWith("NFEValidator.Application.Abstractions")
            .And()
            .AreInterfaces()
            .GetTypes();

        abstractionInterfaces.Should().NotBeEmpty();
    }

    [Fact]
    public void Commands_ShouldBePublic()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ImplementInterface(typeof(ICommand))
            .Should()
            .BePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
