namespace GestaoEstoque.DTOs
{
    public class PedidoDTO
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public DateTime DataPedido { get; set; }
        public List<ProdutoDTO> Produtos { get; set; } = new();

    }
}
