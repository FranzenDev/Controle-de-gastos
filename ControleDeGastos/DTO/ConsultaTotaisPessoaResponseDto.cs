namespace ControleDeGastos.DTO
{
    public class ConsultaTotaisPessoaResponseDto
    {
        public List<PessoasTotaisDto> Pessoas { get; set; } = new();
        public ResumoGeralDto Resumo { get; set; } = new();
    }

}
