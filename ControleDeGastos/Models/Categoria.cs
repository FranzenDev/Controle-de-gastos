using ControleDeGastos.Enums;

namespace ControleDeGastos.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public FinalidadeCategoriaEnum Finalidade { get; set; }
    }
}
