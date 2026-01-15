using ControleDeGastos.Data;
using ControleDeGastos.InjecoesDeDepencia;
using ControleDeGastos.Middlewares;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<PessoaCreateDtoValidator>();
builder.Services
    .AddDatabase(builder.Configuration)
    .AddServices()
    .AddValidators();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Front",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<MiddlewaresExececoes>();
app.UseCors("Front");

app.MapControllers();

app.Run();
