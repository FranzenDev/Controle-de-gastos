using ControleDeGastos.DTO;
using ControleDeGastos.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/categorias")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriaController(ICategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.ListarAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Post(CategoriaDto dto)
    {
        var categoria = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = categoria.Id }, categoria);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.RemoverAsync(id);
        return NoContent();
    }

}
