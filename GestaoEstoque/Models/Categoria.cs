namespace GestaoEstoque.Models
{
    public class Categoria
    {
        public int Id { get; set; } 

        public string Nome {get; set;}

        public Categoria () { }

        public Categoria (string  nome)
        {
            Nome = nome;
        }

    }
}
