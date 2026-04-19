using NFEValidator.Application.ProcessBatch;

namespace NFEValidator.UnitTests.Application;

public class ProcessBatchCommandTests
{
    [Theory]
    [InlineData("input", "output")]
    [InlineData("C:\\input", "C:\\output")]
    [InlineData("/usr/local/input", "/usr/local/output")]
    [InlineData("./relative/input", "./relative/output")]
    public void ProcessBatchCommand_ShouldAcceptVariousPathFormats(string pathInput, string pathOutput)
    {
        // Arrange & Act
        var command = new ProcessBatchCommand(pathInput, pathOutput);

        // Assert
        command.PathInput.Should().Be(pathInput);
        command.PathOutput.Should().Be(pathOutput);
    }
}