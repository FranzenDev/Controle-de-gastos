using ControleDeGastos.Data;
using ControleDeGastos.DTO;
using ControleDeGastos.Models;
using ControleDeGastos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace ControleDeGastos.Services
{ 
    // Aqui no service de Pessoa é realizado o CRUD relacionado a entidade Pessoa.
    public class PessoaService : IPessoaService
    {
        private readonly ControleGastosDbContext _context;

        public PessoaService(ControleGastosDbContext context)
        {
            _context = context;
        }

        public async Task<List<PessoaResponseDto>> ListarAsync()
        {
            return await _context.Pessoas
                .Select(p => new PessoaResponseDto
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Idade = p.Idade
                })
                .ToListAsync();
        }

        public async Task<PessoaResponseDto> CriarAsync(PessoaCreateDto dto)
        {
            var pessoa = new Pessoa
            {
                Nome = dto.Nome,
                Idade = dto.Idade
            };

            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();

            return new PessoaResponseDto
            {
                Id = pessoa.Id,
                Nome = pessoa.Nome,
                Idade = pessoa.Idade
            };
        }

        // Remove uma pessoa do sistema.
        // Ao remover uma pessoa, todas as transações relacionadas
        // também são removidas devido ao relacionamento configurado.
        public async Task<bool> RemoverAsync(int id)
        {
            var pessoa = await _context.Pessoas
                .Include(p => p.Transacoes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pessoa == null)
                return false;

            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
