using NetArchTest.Rules;
using NFEValidator.Application.Abstractions.IO;
using NFEValidator.Application.Abstractions.Messaging;
using FluentAssertions;

namespace NFEValidator.ArchitectureTests;

public class NamingConventionTests : BaseTest
{
    [Fact]
    public void Interfaces_ShouldStartWithI()
    {
        var domainResult = Types.InAssembly(DomainAssembly)
            .That()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith("I")
            .GetResult();

        var applicationResult = Types.InAssembly(ApplicationAssembly)
            .That()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith("I")
            .GetResult();

        var infrastructureResult = Types.InAssembly(InfrastructureAssembly)
            .That()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith("I")
            .GetResult();

        domainResult.IsSuccessful.Should().BeTrue();
        applicationResult.IsSuccessful.Should().BeTrue();
        infrastructureResult.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void CommandHandlers_ShouldHaveCorrectSuffix()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ImplementInterface(typeof(ICommandHandler<>))
            .Should()
            .HaveNameEndingWith("CommandHandler")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Commands_ShouldHaveCorrectSuffix()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ImplementInterface(typeof(ICommand))
            .Should()
            .HaveNameEndingWith("Command")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Validators_ShouldHaveCorrectSuffix()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Application.ProcessBatch.Validators")
            .Should()
            .HaveNameEndingWith("Validator")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void DTOs_ShouldHaveCorrectSuffix()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Application.ProcessBatch.DTOs")
            .And()
            .DoNotHaveName("ResultadoLote")
            .And()
            .DoNotHaveName("ResultadoDocumento")
            .Should()
            .HaveNameEndingWith("Dto")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ApplicationDTOs_ShouldHaveCorrectSuffix()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Application.ProcessBatch.DTOs")
            .Should()
            .HaveNameEndingWith("Dto")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void InfrastructureDTOs_ShouldHaveCorrectSuffix()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.DTOs")
            .Should()
            .HaveNameEndingWith("Dto")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Mappers_ShouldHaveCorrectSuffix()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.Mappers")
            .Should()
            .HaveNameEndingWith("Mapper")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Adapters_ShouldHaveCorrectSuffix()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.Adapters")
            .Should()
            .HaveNameEndingWith("Adapter")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void AsyncMethods_ShouldEndWithAsyncSuffix()
    {
        // Verificar Application (excluindo métodos Handle de handlers, que seguem convenção CQRS)
        var applicationMethods = Types.InAssembly(ApplicationAssembly)
            .GetTypes()
            .SelectMany(t => t.GetMethods())
            .Where(m => m.IsPublic && 
                        (m.ReturnType == typeof(Task) || 
                         (m.ReturnType.IsGenericType && 
                          m.ReturnType.GetGenericTypeDefinition() == typeof(Task<>))))
            .Where(m => !m.Name.EndsWith("Async"))
            .ToList();

        // Verificar Infrastructure
        var infrastructureMethods = Types.InAssembly(InfrastructureAssembly)
            .GetTypes()
            .SelectMany(t => t.GetMethods())
            .Where(m => m.IsPublic && 
                        (m.ReturnType == typeof(Task) || 
                         (m.ReturnType.IsGenericType && 
                          m.ReturnType.GetGenericTypeDefinition() == typeof(Task<>))))
            .Where(m => !m.Name.EndsWith("Async"))
            .ToList();

        // Verificar Worker (excluindo ExecuteAsync que é herdado do BackgroundService)
        var workerMethods = Types.InAssembly(PresentationAssembly)
            .GetTypes()
            .SelectMany(t => t.GetMethods())
            .Where(m => m.IsPublic && 
                        (m.ReturnType == typeof(Task) || 
                         (m.ReturnType.IsGenericType && 
                          m.ReturnType.GetGenericTypeDefinition() == typeof(Task<>))))
            .Where(m => !m.Name.EndsWith("Async") && 
                        !m.Name.StartsWith("get_") && 
                        !m.Name.StartsWith("set_"))
            .ToList();

        applicationMethods.Should().BeEmpty($"Métodos async na Application devem terminar com 'Async': {string.Join(", ", applicationMethods.Select(m => $"{m.DeclaringType?.Name}.{m.Name}"))}");
        infrastructureMethods.Should().BeEmpty($"Métodos async na Infrastructure devem terminar com 'Async': {string.Join(", ", infrastructureMethods.Select(m => $"{m.DeclaringType?.Name}.{m.Name}"))}");
        workerMethods.Should().BeEmpty($"Métodos async no Worker devem terminar com 'Async': {string.Join(", ", workerMethods.Select(m => $"{m.DeclaringType?.Name}.{m.Name}"))}");
    }
}
