using ControleDeGastos.Models;

namespace ControleDeGastos.Validators.Interfaces
{
    public interface ICategoriaValidator
    {
        Task ValidarExclusaoAsync(int categoriaId);
    }
}
