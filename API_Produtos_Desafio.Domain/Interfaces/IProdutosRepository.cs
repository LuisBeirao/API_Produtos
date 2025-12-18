using API_Produtos_Desafio.Domain.Entities;

namespace API_Produtos_Desafio.Domain.Interfaces
{
    public interface IProdutosRepository
    {
        Task CreateAsync(Produtos produto);
        Task<Produtos?> ReadIdAsync(Guid id);
        Task<List<Produtos>> ReadAllAsync();
        Task UpdateAsync(Produtos produto);
        Task DeleteAsync(Produtos produto);
    }
}
