using Microsoft.EntityFrameworkCore;
using API_Produtos_Desafio.Domain.Entities;

namespace API_Produtos_Desafio.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Produtos> Produtos => Set<Produtos>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produtos>(entity =>
            {
                entity.HasKey(p => p.id_produtos_uuid);

                entity.Property(p => p.nome_str)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(p => p.preco_num)
                      .HasPrecision(18, 2);

                entity.Property(p => p.estoque_int)
                      .IsRequired();
            });
        }
    }
}
