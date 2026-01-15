using ControleDeGastos.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace ControleDeGastos.Data
{
         /// DbContext principal da aplicação.
         /// Responsável por:
         /// - Gerenciar a conexão com o banco de dados
         /// - Mapear as entidades para tabelas - em caso de várias tabelas o ideal seria seguir o modelo de mapeamentos separados para cada entidade, para facilitar a manutenção.
         /// - Definir relacionamentos entre as entidades
    public class ControleGastosDbContext : DbContext
    {
        public ControleGastosDbContext(DbContextOptions<ControleGastosDbContext> options)
        : base(options) { }

        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Transacao> Transacoes { get; set; }


            /// Estabelece os relacionamentos e regras de mapeamento
            /// entre as entidades utilizando Fluent API.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transacao>()
                .HasOne(t => t.Pessoa)
                .WithMany(p => p.Transacoes)
                .HasForeignKey(t => t.PessoaId);

            modelBuilder.Entity<Transacao>()
                .HasOne(t => t.Categoria)
                .WithMany()
                .HasForeignKey(t => t.CategoriaId);
        }
    }
}
