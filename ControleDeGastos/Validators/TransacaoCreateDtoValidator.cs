using ControleDeGastos.Resources;
using FluentValidation;
using static ControleDeGastos.DTO.TransacaoDto;

namespace ControleDeGastos.Validators
{
    public class TransacaoCreateDtoValidator : AbstractValidator<TransacaoCreateDto>
    {
        public TransacaoCreateDtoValidator()
        {

            RuleFor(x => x.Valor)
                .GreaterThan(0)
                .WithMessage(MensagensErro.ValorTransacaoInvalido);

            RuleFor(x => x.PessoaId)
                .GreaterThan(0)
                .WithMessage(MensagensErro.PessoaNaoEncontrada);

            RuleFor(x => x.CategoriaId)
                .GreaterThan(0)
                .WithMessage(MensagensErro.CategoriaNaoEncontrada);
        }
    }
}
