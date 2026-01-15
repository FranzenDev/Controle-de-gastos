using ControleDeGastos.DTO;

namespace ControleDeGastos.Services.Interfaces
{
    public interface IRelatorioService
    {
        Task<PessoasTotaisDto?> TotaisPorPessoaAsync(int pessoaId);
        Task<ConsultaTotaisCategoriaResponseDto> TotaisPorCategoriaAsync();
        Task<List<PessoaCategoriaTotaisDto>> ObterTotaisPorPessoaCategoria(int pessoaId);
    }
}
