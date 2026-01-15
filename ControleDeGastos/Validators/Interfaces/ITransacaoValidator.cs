using static ControleDeGastos.DTO.TransacaoDto;

namespace ControleDeGastos.Validators.Interfaces
{
    public interface ITransacaoValidator
    {
        Task ValidarAsync(TransacaoCreateDto dto);
    }
}
