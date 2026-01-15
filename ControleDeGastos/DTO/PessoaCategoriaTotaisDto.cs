namespace ControleDeGastos.DTO
{
    public class PessoaCategoriaTotaisDto
    {
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }

        public decimal Saldo => TotalReceitas - TotalDespesas;
    }
}
