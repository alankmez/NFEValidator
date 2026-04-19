using FluentValidation;
using NFEValidator.Domain.Entities;

namespace NFEValidator.Application.ProcessBatch.Validators;

internal class DocumentValidator : AbstractValidator<Document>
{
    public DocumentValidator()
    {
        RuleFor(x => x.Tipo)
            .Must(t => t == "NFE")
            .WithMessage("tipo invalido");

        RuleFor(x => x.Numero)
            .NotEmpty()
            .WithMessage("numero nao informado");

        RuleFor(x => x.Serie)
            .NotEmpty()
            .WithMessage("serie nao informada");

        RuleFor(x => x.Valor)
            .GreaterThan(0)
            .WithMessage("valor deve ser maior que zero");

        RuleFor(x => x.CnpjEmitente)
            .Must(c=> c is not null && c.All(char.IsDigit) && c.Length == 14)
            .WithMessage("cnpjEmitente invalido");

        RuleFor(x => x.CnpjDestinatario)
            .Must(c => string.IsNullOrWhiteSpace(c) || c.All(char.IsDigit) && c.Length == 14)
            .WithMessage("cnpjDestinatario invalido");

        RuleFor(x => x.DataEmissao)
            .Must(d => d != default)
            .WithMessage("dataEmissao invalida");
    }
}
