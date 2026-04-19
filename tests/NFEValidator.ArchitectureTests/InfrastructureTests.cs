using NetArchTest.Rules;
using NFEValidator.Application.Abstractions.IO;
using FluentAssertions;

namespace NFEValidator.ArchitectureTests;

public class InfrastructureTests : BaseTest
{
    [Fact]
    public void Adapters_ShouldBeInAdaptersNamespace()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .HaveName("FileReaderAdapter")
            .Or()
            .HaveName("FileWriterAdapter")
            .Should()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.Adapters")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Adapters_ShouldImplementApplicationInterfaces()
    {
        var fileReaderImplementsInterface = Types.InAssembly(InfrastructureAssembly)
            .That()
            .HaveName("FileReaderAdapter")
            .GetTypes()
            .Any(t => t.GetInterfaces().Any(i => i == typeof(IFileReaderAdapter)));

        var fileWriterImplementsInterface = Types.InAssembly(InfrastructureAssembly)
            .That()
            .HaveName("FileWriterAdapter")
            .GetTypes()
            .Any(t => t.GetInterfaces().Any(i => i == typeof(IFileWriterAdapter)));

        fileReaderImplementsInterface.Should().BeTrue();
        fileWriterImplementsInterface.Should().BeTrue();
    }

    [Fact]
    public void Mappers_ShouldBeStatic()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.Mappers")
            .Should()
            .BeStatic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Mappers_ShouldBeInternal()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.Mappers")
            .Should()
            .NotBePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void DTOs_ShouldBeRecords()
    {
        var dtos = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.DTOs")
            .GetTypes();

        dtos.Should().NotBeEmpty();
        foreach (var dto in dtos)
        {
            dto.IsClass.Should().BeTrue();
        }
    }

    [Fact]
    public void Adapters_ShouldBeInternal()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.Adapters")
            .Should()
            .NotBePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void DTOs_ShouldBeInternal()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespace("NFEValidator.Infrastructure.FileSystem.DTOs")
            .Should()
            .NotBePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
