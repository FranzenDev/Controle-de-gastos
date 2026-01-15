using ControleDeGastos.DTO;
using ControleDeGastos.Resources;
using FluentValidation;

namespace ControleDeGastos.Validators
{
    public class CategoriaDtoValidator : AbstractValidator<CategoriaDto>
    {
        public CategoriaDtoValidator()
        {
            RuleFor(x => x.Descricao)
                .NotEmpty()
                .WithMessage(MensagensErro.DescricaoObrigatoria);

            RuleFor(x => x.Finalidade)
                .IsInEnum()
                .WithMessage(MensagensErro.FinalidadeInvalida);
        }
    }
}
