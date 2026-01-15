using ControleDeGastos.Data;
using ControleDeGastos.Enums;
using ControleDeGastos.Exceptions;
using ControleDeGastos.Resources;
using ControleDeGastos.Validators.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using static ControleDeGastos.DTO.TransacaoDto;

public class TransacaoValidator : ITransacaoValidator
{
    private readonly ControleGastosDbContext _context;

    public TransacaoValidator(ControleGastosDbContext context)
    {
        _context = context;
    }

    // Validações aplicadas:
    // - Existência da pessoa
    // - Restrição de idade para receitas
    // - Existência da categoria
    // - Compatibilidade entre tipo da transação e finalidade da categoria
    public async Task ValidarAsync(TransacaoCreateDto dto)
    {
        var pessoa = await _context.Pessoas
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == dto.PessoaId);

        if (pessoa == null)
            throw new Excecoes(MensagensErro.PessoaNaoEncontrada);

        if (pessoa.Idade < 18 && dto.Tipo == TipoTransacaoEnum.Receita)
            throw new Excecoes(string.Format(
                        MensagensErro.RestricaoMenorDeIdade,
                        pessoa.Nome
                    ));

        var categoria = await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == dto.CategoriaId);

        if (categoria == null)
            throw new Excecoes(MensagensErro.CategoriaNaoEncontrada);

        if (dto.Tipo == TipoTransacaoEnum.Despesa &&
            categoria.Finalidade == FinalidadeCategoriaEnum.Receita)
        {
            throw new Excecoes(MensagensErro.CategoriaIncompativelDespesa);
        }

        if (dto.Tipo == TipoTransacaoEnum.Receita &&
            categoria.Finalidade == FinalidadeCategoriaEnum.Despesa)
        {
            throw new Excecoes(MensagensErro.CategoriaIncompativelReceita);
        }
    }
}
