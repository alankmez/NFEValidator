using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NFEValidator.Application.Abstractions.Messaging;
using NFEValidator.Application.ProcessBatch;
using NFEValidator.Worker;

namespace NFEValidator.UnitTests.Worker;

public class WorkerTests
{
    private readonly Mock<ILogger<NFEValidator.Worker.Worker>> _loggerMock;
    private readonly Mock<IOptions<PathOptions>> _pathOptionsMock;
    private readonly Mock<ICommandHandler<ProcessBatchCommand>> _handlerMock;
    private readonly NFEValidator.Worker.Worker _worker;

    public WorkerTests()
    {
        _loggerMock = new Mock<ILogger<NFEValidator.Worker.Worker>>();
        _pathOptionsMock = new Mock<IOptions<PathOptions>>();
        _handlerMock = new Mock<ICommandHandler<ProcessBatchCommand>>();
        
        var pathOptions = new PathOptions
        {
            Input = "input/path",
            Output = "output/path"
        };
        _pathOptionsMock.Setup(p => p.Value).Returns(pathOptions);

        _worker = new NFEValidator.Worker.Worker(
            _loggerMock.Object,
            _pathOptionsMock.Object,
            _handlerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCallHandlerWithCorrectCommand()
    {
        // Arrange
        var expectedCommand = new ProcessBatchCommand("input/path", "output/path");
        _handlerMock.Setup(h => h.HandleAsync(It.IsAny<ProcessBatchCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

        // Act
        await _worker.StartAsync(CancellationToken.None);
        await Task.Delay(100); // Give some time for ExecuteAsync to run
        await _worker.StopAsync(CancellationToken.None);

        // Assert
        _handlerMock.Verify(
            h => h.HandleAsync(
                It.Is<ProcessBatchCommand>(c => c.PathInput == "input/path" && c.PathOutput == "output/path"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldPassCancellationTokenToHandler()
    {
        // Arrange
        var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        _handlerMock.Setup(h => h.HandleAsync(It.IsAny<ProcessBatchCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

        // Act
        var task = _worker.StartAsync(cancellationToken);
        await Task.Delay(100); // Give some time for ExecuteAsync to run
        cancellationTokenSource.Cancel();
        
        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            // Expected when cancellation token is triggered
        }

        // Assert
        _handlerMock.Verify(
            h => h.HandleAsync(It.IsAny<ProcessBatchCommand>(), It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldUseCorrectPathsFromOptions()
    {
        // Arrange
        var customPathOptions = new PathOptions
        {
            Input = "custom/input",
            Output = "custom/output"
        };
        _pathOptionsMock.Setup(p => p.Value).Returns(customPathOptions);

        var customWorker = new NFEValidator.Worker.Worker(
            _loggerMock.Object,
            _pathOptionsMock.Object,
            _handlerMock.Object);

        _handlerMock.Setup(h => h.HandleAsync(It.IsAny<ProcessBatchCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.CompletedTask);

        // Act
        await customWorker.StartAsync(CancellationToken.None);
        await Task.Delay(100); // Give some time for ExecuteAsync to run
        await customWorker.StopAsync(CancellationToken.None);

        // Assert
        _handlerMock.Verify(
            h => h.HandleAsync(
                It.Is<ProcessBatchCommand>(c => c.PathInput == "custom/input" && c.PathOutput == "custom/output"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldCallHandler_EvenWhenExceptionOccurs()
    {
        // Arrange
        var expectedException = new InvalidOperationException("Test exception");
        _handlerMock.Setup(h => h.HandleAsync(It.IsAny<ProcessBatchCommand>(), It.IsAny<CancellationToken>()))
                   .ThrowsAsync(expectedException);

        // Act
        await _worker.StartAsync(CancellationToken.None);
        await Task.Delay(200); // Give some time for ExecuteAsync to run and throw
        await _worker.StopAsync(CancellationToken.None);

        // Assert - Verify the handler was called despite the exception
        _handlerMock.Verify(
            h => h.HandleAsync(It.IsAny<ProcessBatchCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}