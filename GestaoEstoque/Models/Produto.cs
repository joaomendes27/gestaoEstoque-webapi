namespace GestaoEstoque.Models
{
    public class Produto
    {
        public int Id { get; set; } 
        public string Nome { get; set; }
        public double ValorUnitario { get; set; }
        
        public Categoria Categoria  { get; set; }

        public Produto  () { }

        public Produto (string nome, double valorUnitario,  Categoria categoria)
        {
            Nome = nome;
            ValorUnitario = valorUnitario;
            Categoria = categoria;
        }
    }
}
