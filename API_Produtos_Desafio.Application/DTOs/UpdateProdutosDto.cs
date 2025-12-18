namespace API_Produtos_Desafio.Application.DTOs
{
    public class UpdateProdutosDto
    {
        /// <example>Produto Exemplo</example>
        public string nome_str { get; set; } = null!;
        /// <example>Descrição opcional</example>
        public string? descricao_str { get; set; }
        /// <example>99.90</example>
        public decimal preco_num { get; set; }
        /// <example>10</example>
        public int estoque_int { get; set; }
    }
}
