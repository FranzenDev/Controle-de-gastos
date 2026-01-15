using ControleDeGastos.Data;
using ControleDeGastos.DTO;
using ControleDeGastos.Enums;
using ControleDeGastos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

public class RelatorioService : IRelatorioService
{
    private readonly ControleGastosDbContext _context;

    public RelatorioService(ControleGastosDbContext context)
    {
        _context = context;
    }

    // Retorna o resumo financeiro de uma pessoa específica.
    public async Task<PessoasTotaisDto?> TotaisPorPessoaAsync(int pessoaId)
    {
        var resultado = await _context.Transacoes
            .AsNoTracking()
            .Include(t => t.Pessoa)
            .Where(t => t.PessoaId == pessoaId)
            .GroupBy(t => new { t.PessoaId, t.Pessoa.Nome })
            .Select(g => new PessoasTotaisDto
            {
                PessoaId = g.Key.PessoaId,
                Nome = g.Key.Nome,
                TotalReceitas = g
                    .Where(t => t.Tipo == TipoTransacaoEnum.Receita)
                    .Sum(t => t.Valor),
                TotalDespesas = g
                    .Where(t => t.Tipo == TipoTransacaoEnum.Despesa)
                    .Sum(t => t.Valor)
            })
            .FirstOrDefaultAsync();

        return resultado;
    }

    public async Task<ConsultaTotaisCategoriaResponseDto> TotaisPorCategoriaAsync()
    {
        var categorias = await _context.Transacoes
            .AsNoTracking()
            .Include(t => t.Categoria)
            .GroupBy(t => new { t.CategoriaId, t.Categoria.Descricao })
            .Select(g => new CategoriaTotaisDto
            {
                CategoriaId = g.Key.CategoriaId,
                Descricao = g.Key.Descricao,
                TotalReceitas = g
                    .Where(t => t.Tipo == TipoTransacaoEnum.Receita)
                    .Sum(t => t.Valor),
                TotalDespesas = g
                    .Where(t => t.Tipo == TipoTransacaoEnum.Despesa)
                    .Sum(t => t.Valor)
            })
            .ToListAsync();

        var resumo = new ResumoGeralDto
        {
            TotalReceitas = categorias.Sum(c => c.TotalReceitas),
            TotalDespesas = categorias.Sum(c => c.TotalDespesas)
        };

        return new ConsultaTotaisCategoriaResponseDto
        {
            Categorias = categorias,
            Resumo = resumo
        };
    }

    public async Task<List<PessoaCategoriaTotaisDto>> ObterTotaisPorPessoaCategoria(int pessoaId)
    {
        return await _context.Transacoes
            .Where(t => t.PessoaId == pessoaId)
            .GroupBy(t => t.Categoria)
            .Select(g => new PessoaCategoriaTotaisDto
            {
                CategoriaId = g.Key.Id,
                Categoria = g.Key.Descricao,

                TotalReceitas = g
                    .Where(t => t.Tipo == TipoTransacaoEnum.Receita)
                    .Sum(t => (decimal?)t.Valor) ?? 0,

                TotalDespesas = g
                    .Where(t => t.Tipo == TipoTransacaoEnum.Despesa)
                    .Sum(t => (decimal?)t.Valor) ?? 0
            })
            .ToListAsync();
    }
}
