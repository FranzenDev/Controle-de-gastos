using ControleDeGastos.Services;
using ControleDeGastos.Services.Interfaces;
using ControleDeGastos.Validators;
using ControleDeGastos.Validators.Interfaces;
using FluentValidation;
using FluentValidation.AspNetCore;

public static class ServiceInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IPessoaService, PessoaService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<ITransacaoService, TransacaoService>();
        services.AddScoped<IRelatorioService, RelatorioService>();

        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<Program>();

        return services;
    }
    
}