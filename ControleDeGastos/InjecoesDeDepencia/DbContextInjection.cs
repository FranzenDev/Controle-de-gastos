using ControleDeGastos.Data;
using Microsoft.EntityFrameworkCore;
using System;

public static class DbContextInjection
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ControleGastosDbContext>(options =>
            options.UseSqlite("Data Source=controledegastosdb.db"));

        return services;
    }
}