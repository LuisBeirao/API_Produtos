using API_Produtos_Desafio.Application.DTOs;
using API_Produtos_Desafio.Application.Services;
using API_Produtos_Desafio.Domain.Entities;
using API_Produtos_Desafio.Domain.Interfaces;
using Moq;
using Xunit;

namespace API_Produtos_Desafio.Tests
{
    public class ProdutosTests
    {
        private readonly Mock<IProdutosRepository> _repositoryMock;
        private readonly ProdutosService _service;

        public ProdutosTests()
        {
            _repositoryMock = new Mock<IProdutosRepository>();
            _service = new ProdutosService(_repositoryMock.Object);
        }
        [Fact]
        public async Task Deve_Criar_Produto_Valido()
        {
            var dto = new CreateProdutosDto
            {
                nome_str = "Produto Teste",
                preco_num = 100,
                estoque_int = 10
            };

            var id = await _service.CreateAsync(dto);

            _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Produtos>()), Times.Once);
            Assert.NotEqual(Guid.Empty, id);
        }
        [Fact]
        public async Task Nao_Deve_Criar_Produto_Com_Preco_Negativo()
        {
            var dto = new CreateProdutosDto
            {
                nome_str = "Produto Inválido",
                preco_num = -10,
                estoque_int = 5
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
            _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Produtos>()), Times.Never);
        }
        [Fact]
        public async Task Nao_Deve_Atualizar_Produto_Inexistente()
        {
            _repositoryMock
                .Setup(r => r.ReadIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Produtos?)null);

            var dto = new UpdateProdutosDto
            {
                nome_str = "Atualizado",
                preco_num = 50,
                estoque_int = 3
            };

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync(Guid.NewGuid(), dto));
        }
        [Fact]
        public async Task Deve_Excluir_Produto()
        {
            var produto = new Produtos
            (
                nome : "Produto",
                preco: 10,
                estoque: 1
            );

            _repositoryMock
                .Setup(r => r.ReadIdAsync(produto.id_produtos_uuid))
                .ReturnsAsync(produto);

            await _service.DeleteAsync(produto.id_produtos_uuid);

            _repositoryMock.Verify(r => r.DeleteAsync(produto), Times.Once);
        }
        [Fact]
        public async Task Consulta_De_Produto_Inexistente_Deve_Retornar_Null()
        {
            _repositoryMock
                .Setup(r => r.ReadIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Produtos?)null);

            var result = await _service.ReadIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }
    }
}
