using ControleDeGastos.DTO;
using ControleDeGastos.Resources;
using FluentValidation;

public class PessoaCreateDtoValidator : AbstractValidator<PessoaCreateDto>
{
    public PessoaCreateDtoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
            .WithMessage(MensagensErro.NomeObrigatorio);

        RuleFor(x => x.Idade)
            .GreaterThan(0)
            .WithMessage(MensagensErro.IdadeInvalida);
    }
}