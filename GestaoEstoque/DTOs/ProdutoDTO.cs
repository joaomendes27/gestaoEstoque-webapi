using GestaoEstoque.Models;

namespace GestaoEstoque.DTOs
{
    public class ProdutoDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double ValorUnitario { get; set; }
        public Categoria Categoria { get; set; }

    }
}
