namespace API_Produtos_Desafio.Domain.Entities
{
    public class Produtos
    {
        public Guid id_produtos_uuid { get; private set; }
        public string nome_str { get; private set; } = null!;
        public string? descricao_str { get; private set; }
        public decimal preco_num { get; private set; }
        public int estoque_int { get; private set; }

        protected Produtos() { }
        public Produtos(string nome, decimal preco, int estoque, string? descricao = null)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório");

            if (preco <= 0)
                throw new ArgumentException("Preço deve ser maior que zero");

            if (estoque < 0)
                throw new ArgumentException("Quantidade em estoque inválida");

            id_produtos_uuid = Guid.NewGuid();
            nome_str = nome;
            preco_num = preco;
            estoque_int = estoque;
            descricao_str = descricao;
        }
        public void Update(string nome, decimal preco, int quantidade, string? descricao)
        {
            if (preco <= 0)
                throw new ArgumentException("Preço inválido");

            nome_str = nome;
            preco_num = preco;
            estoque_int = quantidade;
            descricao_str = descricao;
        }
    }
}
