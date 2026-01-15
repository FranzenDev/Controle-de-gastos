using ControleDeGastos.Data;
using ControleDeGastos.Exceptions;
using ControleDeGastos.Resources;
using ControleDeGastos.Validators.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace ControleDeGastos.Validators
{
    public class CategoriaValidator : ICategoriaValidator
    {
        private readonly ControleGastosDbContext _context;

        public CategoriaValidator(ControleGastosDbContext context)
        {
            _context = context;
        }

        // Regras aplicadas:
        // - A categoria deve existir
        // - A categoria não pode possuir transações vinculadas
        public async Task ValidarExclusaoAsync(int categoriaId)
        {
            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == categoriaId);

            if (categoria == null)
                throw new Excecoes(
                        MensagensErro.CategoriaNaoEncontrada);
        // Verifica se existem transações vinculadas à categoria
            var possuiTransacoes = await _context.Transacoes
                .AnyAsync(t => t.CategoriaId == categoriaId);
        // Caso existam transações, a exclusão não é permitida
            if (possuiTransacoes)
                throw new Excecoes(
                    string.Format(
                        MensagensErro.CategoriaPossuiTransacoes,
                        categoria.Descricao
                    )
                );
        }
    }
}
