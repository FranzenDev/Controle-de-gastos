namespace ControleDeGastos.DTO
{
    public class ConsultaTotaisCategoriaResponseDto
    {
        public List<CategoriaTotaisDto> Categorias { get; set; } = new();
        public ResumoGeralDto Resumo { get; set; } = new();
    }

}
