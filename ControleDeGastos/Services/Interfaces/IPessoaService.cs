using ControleDeGastos.DTO;

namespace ControleDeGastos.Services.Interfaces
{
    public interface IPessoaService
    {
        Task<List<PessoaResponseDto>> ListarAsync();
        Task<PessoaResponseDto> CriarAsync(PessoaCreateDto dto);
        Task<bool> RemoverAsync(int id);
    }
}
