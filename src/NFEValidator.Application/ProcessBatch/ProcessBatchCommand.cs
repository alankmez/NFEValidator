using NFEValidator.Application.Abstractions.Messaging;

namespace NFEValidator.Application.ProcessBatch;

public sealed record ProcessBatchCommand(
    string PathInput,
    string PathOutput
) : ICommand;