using ControleDeGastos.Enums;

namespace ControleDeGastos.DTO
{
    public class TransacaoDto
    {
        public class TransacaoCreateDto
        {
            public string Descricao { get; set; } = string.Empty;
            public decimal Valor { get; set; }
            public TipoTransacaoEnum Tipo { get; set; }
            public int PessoaId { get; set; }
            public int CategoriaId { get; set; }
        }
        public class TransacaoResponseDto
        {
            public int Id { get; set; }
            public string Descricao { get; set; } = string.Empty;
            public decimal Valor { get; set; }
            public TipoTransacaoEnum Tipo { get; set; }
            public string Pessoa { get; set; } = string.Empty;
            public string Categoria { get; set; } = string.Empty;
        }
    }
}
