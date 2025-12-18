using Microsoft.AspNetCore.Mvc;
using API_Produtos_Desafio.Application.DTOs;
using API_Produtos_Desafio.Application.Services;
using Microsoft.AspNetCore.Authorization;

namespace API_Produtos_Desafio.API.Controllers
{
    /// <summary>
    /// Gerenciamento de produtos
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/produtos")]
    public class ProdutosController : ControllerBase
    {
        private readonly ProdutosService _service;
        public ProdutosController(ProdutosService service)
        {
            _service = service;
        }
        /// <summary>
        /// Cria um novo produto.
        /// </summary>
        /// <param name="dto">Dados do produto</param>
        /// <returns>ID do produto criado</returns>
        /// <response code="201">Produto criado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        /// <response code="401">Não autorizado</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create(CreateProdutosDto dto)
        {
            var id = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(ReadId), new { id }, null);
        }
        /// <summary>
        /// Atualiza um produto.
        /// </summary>
        /// <param name="id">ID do produto</param>
        /// <param name="dto">Dados atualizados</param>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, UpdateProdutosDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }
        /// <summary>
        /// Lista todos os produtos.
        /// </summary>
        [HttpGet("ReadAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var produtos = await _service.ReadAllAsync();
            return Ok(produtos);
        }
        /// <summary>
        /// Retorna um produto pelo ID.
        /// </summary>
        /// <param name="id">ID do produto</param>
        /// <response code="200">Produto encontrado</response>
        /// <response code="404">Produto não encontrado</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ReadId(Guid id)
        {
            var product = await _service.ReadIdAsync(id);
            return product is null ? NotFound() : Ok(product);
        }
        /// <summary>
        /// Apaga um produto pelo ID.
        /// </summary>
        /// <param name="id">ID do produto</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
