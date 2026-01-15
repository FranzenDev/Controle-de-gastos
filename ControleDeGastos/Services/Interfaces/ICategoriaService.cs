using ControleDeGastos.DTO;

namespace ControleDeGastos.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<CategoriaResponseDto> CriarAsync(CategoriaDto dto);
        Task<List<CategoriaResponseDto>> ListarAsync();
        Task RemoverAsync(int id);
    }
}
