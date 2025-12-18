using API_Produtos_Desafio.Application.DTOs;
using API_Produtos_Desafio.Domain.Entities;
using API_Produtos_Desafio.Domain.Interfaces;

namespace API_Produtos_Desafio.Application.Services
{
    public class ProdutosService
    {
        private readonly IProdutosRepository _repository;

        public ProdutosService(IProdutosRepository repository)
        {
            _repository = repository;
        }
        public async Task<Guid> CreateAsync(CreateProdutosDto dto)
        {
            var produto = new Produtos(
                dto.nome_str,
                dto.preco_num,
                dto.estoque_int,
                dto.descricao_str);

            await _repository.CreateAsync(produto);
            return produto.id_produtos_uuid;
        }
        public async Task UpdateAsync(Guid id, UpdateProdutosDto dto)
        {
            var produto = await _repository.ReadIdAsync(id)
                ?? throw new KeyNotFoundException("Produto não encontrado");

            produto.Update(
                dto.nome_str,
                dto.preco_num,
                dto.estoque_int,
                dto.descricao_str);

            await _repository.UpdateAsync(produto);
        }
        public async Task DeleteAsync(Guid id)
        {
            var produto = await _repository.ReadIdAsync(id)
                ?? throw new KeyNotFoundException("Produto não encontrado");

            await _repository.DeleteAsync(produto);
        }
        public Task<Produtos?> ReadIdAsync(Guid id)
        => _repository.ReadIdAsync(id);

        public Task<List<Produtos>> ReadAllAsync()
            => _repository.ReadAllAsync();
    }
}
