using GestaoEstoque.Models.Enum;

namespace GestaoEstoque.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public DateTime DataPedido { get; set; }
        public StatusPedidoEnum StatusPedido { get; set; }
        public ICollection<Produto>? Produtos { get; set; } = new List<Produto>();

        public Pedido() { }

        public Pedido(string descricao, DateTime dataPedido, StatusPedidoEnum statusPedido, ICollection<Produto> produtos)
        {
            Descricao = descricao;
            DataPedido = dataPedido;
            StatusPedido = statusPedido;
            Produtos = produtos;
        }
    }
}
