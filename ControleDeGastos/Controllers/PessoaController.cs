using ControleDeGastos.DTO;
using ControleDeGastos.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/pessoas")]
public class PessoaController : ControllerBase
{
    private readonly IPessoaService _service;

    public PessoaController(IPessoaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.ListarAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post(PessoaCreateDto dto)
    {
        var pessoa = await _service.CriarAsync(dto);
        return Ok(pessoa);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var removido = await _service.RemoverAsync(id);
        if (!removido)
            return NotFound();

        return NoContent();
    }
}
