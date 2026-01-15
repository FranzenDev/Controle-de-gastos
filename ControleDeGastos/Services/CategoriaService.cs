using ControleDeGastos.Data;
using ControleDeGastos.DTO;
using ControleDeGastos.Models;
using ControleDeGastos.Resources;
using ControleDeGastos.Services.Interfaces;
using ControleDeGastos.Validators.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace ControleDeGastos.Services
{   
    // Aqui no service de categoria é realizado o CRUD relacionado a entidade categoria.
    public class CategoriaService : ICategoriaService
    {
        private readonly ControleGastosDbContext _context;
        private readonly ICategoriaValidator _validator;
        public CategoriaService(ControleGastosDbContext context, ICategoriaValidator validator)
        {
            _context = context;
            _validator = validator;
        }

        public async Task<CategoriaResponseDto> CriarAsync(CategoriaDto dto)
        {
            var categoria = new Categoria
            {
                Descricao = dto.Descricao,
                Finalidade = dto.Finalidade
            };
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return new CategoriaResponseDto
            {
                Id = categoria.Id,
                Descricao = categoria.Descricao,
                Finalidade = categoria.Finalidade
            };
        }

        public async Task<List<CategoriaResponseDto>> ListarAsync()
        {
            return await _context.Categorias
                .AsNoTracking()
                .Select(c => new CategoriaResponseDto
                {
                    Id = c.Id,
                    Descricao = c.Descricao,
                    Finalidade = c.Finalidade
                })
                .ToListAsync();
        }
        public async Task RemoverAsync(int id)
        {
            //Valida a exclusão antes de ser realizada.
            await _validator.ValidarExclusaoAsync(id);

            var categoria = await _context.Categorias.FindAsync(id);

            _context.Categorias.Remove(categoria!);
            await _context.SaveChangesAsync();
        }

    }
}
