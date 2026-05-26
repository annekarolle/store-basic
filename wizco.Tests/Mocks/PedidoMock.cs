using StoreWiz.Entity;
using StoreWiz.Enums;

namespace wizco.Tests.Mocks
{
    public static class PedidoMock
    {
        public static Pedido Novo(int id = 1, int clienteId = 1)
            => new Pedido
            {
                Id = id,
                ClienteId = clienteId,
                Status = PedidoStatus.Novo,
                DataCriacao = System.DateTime.UtcNow
            };

        public static Pedido ComItens(int id = 1, int produtoId = 1, int quantidade = 2, decimal precoUnitario = 10.50m)
        {
            var pedido = Novo(id);
            pedido.ItensPedido.Add(new ItemPedido
            {
                Id = 1,
                PedidoId = id,
                ProdutoId = produtoId,
                Quantidade = quantidade,
                PrecoUnitario = precoUnitario
            });
            pedido.CalcularValorTotal();
            return pedido;
        }
    }
}
