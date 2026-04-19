using System.Reflection;
using NFEValidator.Application.Abstractions.Messaging;
using NFEValidator.Domain.Entities;
using NFEValidator.Infrastructure.FileSystem.Adapters;

namespace NFEValidator.ArchitectureTests;

public abstract class BaseTest
{
    protected static readonly Assembly DomainAssembly = typeof(Batch).Assembly;
    protected static readonly Assembly ApplicationAssembly = typeof(ICommand).Assembly;
    protected static readonly Assembly InfrastructureAssembly = typeof(FileReaderAdapter).Assembly;
    protected static readonly Assembly PresentationAssembly = typeof(Worker.Worker).Assembly;
}
