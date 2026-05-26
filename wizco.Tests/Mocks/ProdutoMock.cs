using StoreWiz.Entity;

namespace wizco.Tests.Mocks
{
    public static class ProdutoMock
    {
        public static Produto Disponivel(int id = 1, string nome = "Produto Teste", decimal preco = 10.50m, int estoque = 100)
            => new Produto
            {
                Id = id,
                Nome = nome,
                Descricao = "Descricao teste",
                Preco = preco,
                Estoque = estoque,
                IsActived = true
            };

        public static Produto SemEstoque(int id = 1)
            => Disponivel(id: id, estoque: 0);
    }
}
