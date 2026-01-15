using static ControleDeGastos.DTO.TransacaoDto;

namespace ControleDeGastos.Services.Interfaces
{
    public interface ITransacaoService
    {
        Task<TransacaoResponseDto> CriarAsync(TransacaoCreateDto dto);
        Task<List<TransacaoResponseDto>> ListarAsync();
    }
}
