using ControleDeGastos.Enums;

namespace ControleDeGastos.DTO
{
    public class CategoriaDto
    {
        public string Descricao { get; set; } = string.Empty;
        public FinalidadeCategoriaEnum Finalidade { get; set; }
    }
    public class CategoriaResponseDto
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public FinalidadeCategoriaEnum Finalidade { get; set; }
    }
}
