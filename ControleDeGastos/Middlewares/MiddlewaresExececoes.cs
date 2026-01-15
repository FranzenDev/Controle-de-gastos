using ControleDeGastos.Exceptions;
using System.Net;
using System.Text.Json;

namespace ControleDeGastos.Middlewares
{         // Middleware responsável por interceptar exceções lançadas
          // durante o processamento das requisições HTTP.
          // Ele padroniza as respostas de erro da API, garantindo
          // que o frontend sempre receba um JSON consistente.
    public class MiddlewaresExececoes
    {
        private readonly RequestDelegate _next;

        public MiddlewaresExececoes(RequestDelegate next)
        {
            _next = next;
        }
            // Envolve a execução da requisição em um bloco try/catch
            // para capturar exceções específicas da aplicação e
            // exceções genéricas.
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Excecoes ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    success = false,
                    error = ex.Message
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
            catch (Exception)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    success = false,
                    error = "Erro interno do servidor."
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
