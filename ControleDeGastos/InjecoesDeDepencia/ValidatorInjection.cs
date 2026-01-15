using ControleDeGastos.Validators;
using ControleDeGastos.Validators.Interfaces;

namespace ControleDeGastos.InjecoesDeDepencia
{
    public static class ValidatorInjection
    {
        public static IServiceCollection AddValidators(this IServiceCollection services)
        {
            services.AddScoped<ITransacaoValidator, TransacaoValidator>();
            services.AddScoped<ICategoriaValidator, CategoriaValidator>();
            return services;
        }
    }
}
