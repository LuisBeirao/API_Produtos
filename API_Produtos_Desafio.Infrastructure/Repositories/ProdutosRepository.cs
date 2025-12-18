using Microsoft.EntityFrameworkCore;
using API_Produtos_Desafio.Domain.Entities;
using API_Produtos_Desafio.Domain.Interfaces;
using API_Produtos_Desafio.Infrastructure.Context;

namespace API_Produtos_Desafio.Infrastructure.Repositories
{
    public class ProdutosRepository : IProdutosRepository
    {
        private readonly AppDbContext _context;

        public ProdutosRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(Produtos produto)
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
        }
        public Task<Produtos?> ReadIdAsync(Guid id)
        => _context.Produtos.FirstOrDefaultAsync(p => p.id_produtos_uuid == id);
        public Task<List<Produtos>> ReadAllAsync()
            => _context.Produtos.ToListAsync();
        public async Task UpdateAsync(Produtos produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Produtos produto)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();

        }
    }
}
