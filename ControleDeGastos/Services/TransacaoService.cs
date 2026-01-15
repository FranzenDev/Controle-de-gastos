using ControleDeGastos.Data;
using ControleDeGastos.Enums;
using ControleDeGastos.Models;
using ControleDeGastos.Services.Interfaces;
using ControleDeGastos.Validators.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using static ControleDeGastos.DTO.TransacaoDto;

namespace ControleDeGastos.Services
{
    public class TransacaoService : ITransacaoService
    {
        private readonly ControleGastosDbContext _context;
        private readonly ITransacaoValidator _validator;

        public TransacaoService(
            ControleGastosDbContext context,
            ITransacaoValidator validator)
        {
            _context = context;
            _validator = validator;
        }

        public async Task<TransacaoResponseDto> CriarAsync(TransacaoCreateDto dto)
        {
            // Antes da criação, todas as regras de negócio são validadas,
            // como:
            // - Existência da pessoa
            // - Existência da categoria
            // - Compatibilidade entre tipo da transação e finalidade da categoria
            await _validator.ValidarAsync(dto);

            var transacao = new Transacao
            {
                Descricao = dto.Descricao,
                Valor = dto.Valor,
                Tipo = dto.Tipo,
                PessoaId = dto.PessoaId,
                CategoriaId = dto.CategoriaId
            };

            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();

            var pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);
            var categoria = await _context.Categorias.FindAsync(dto.CategoriaId);

            return new TransacaoResponseDto
            {
                Id = transacao.Id,
                Descricao = transacao.Descricao,
                Valor = transacao.Valor,
                Tipo = transacao.Tipo,
                Pessoa = pessoa!.Nome,
                Categoria = categoria!.Descricao
            };
        }

        public async Task<List<TransacaoResponseDto>> ListarAsync()
        {
            return await _context.Transacoes
    .AsNoTracking()
    .Include(t => t.Pessoa)
    .Include(t => t.Categoria)
    .Select(t => new TransacaoResponseDto
    {
        Id = t.Id,
        Descricao = t.Descricao,
        Valor = t.Valor,
        Tipo = t.Tipo,
        Pessoa = t.Pessoa.Nome,
        Categoria = t.Categoria.Descricao
    })
    .ToListAsync();
        }
    }
}
