using ControleDeGastos.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/relatorios")]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioService _service;

    public RelatoriosController(IRelatorioService service)
    {
        _service = service;
    }

    [HttpGet("totais-por-pessoa/{pessoaId}")]
    public async Task<IActionResult> TotaisPorPessoa(int pessoaId)
    {
        var resultado = await _service.TotaisPorPessoaAsync(pessoaId);

        if (resultado == null)
            return NotFound("Pessoa não possui transações.");

        return Ok(resultado);
    }

    [HttpGet("totais-por-categoria")]
    public async Task<IActionResult> TotaisPorCategoria()
    {
        return Ok(await _service.TotaisPorCategoriaAsync());
    }

    [HttpGet("pessoa/{pessoaId}/categorias")]
    public async Task<IActionResult> TotaisPorCategoriaPessoa(int pessoaId)
    {
        var dados = await _service.ObterTotaisPorPessoaCategoria(pessoaId);
        return Ok(dados);
    }

}
