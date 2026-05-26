using StoreWiz.Enums;

namespace StoreWiz.Entity
{
  
    public class Produto : Entitys
    {

        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public bool IsActived { get; set; } = true;

        public Produto() { }

        public void AtualizarEstoque(int quantidade)
        {
            Estoque -= quantidade;
        }

        public void Desativar()
        {
            IsActived = false;      
            DataDesativacao = DateTime.Now;
        }

        public void AlterarPreco(decimal novoPreco)
        {
            Preco = novoPreco;
            DataAtualizacao = DateTime.Now;
        }

        public void AtualizarProduto(string nome, string descricao, decimal? preco)
        {
            Nome = nome;
            Descricao = descricao;


            if (preco.HasValue)
            {
                Preco = preco.Value;
            }

            DataAtualizacao = DateTime.Now;
        }

    }
}
