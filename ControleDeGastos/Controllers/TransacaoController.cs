using ControleDeGastos.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static ControleDeGastos.DTO.TransacaoDto;

[ApiController]
[Route("api/transacoes")]
public class TransacaoController : ControllerBase
{
    private readonly ITransacaoService _service;

    public TransacaoController(ITransacaoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.ListarAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post(TransacaoCreateDto dto)
    {
            var transacao = await _service.CriarAsync(dto);
            return Ok(transacao);
    }
}
