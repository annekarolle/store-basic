using System.Collections.Generic;
using StoreWiz.DTO;

namespace wizco.Tests.Mocks
{
    public static class SavePedidoDTOMock
    {
        public static SavePedidoDTO Valido(int clienteId = 1, int produtoId = 1, int quantidade = 2)
            => new SavePedidoDTO
            {
                ClienteId = clienteId,
                Itens = new List<ItemPedidoDTO>
                {
                    new ItemPedidoDTO { ProdutoId = produtoId, Quantidade = quantidade }
                }
            };

        public static SavePedidoDTO SemItens(int clienteId = 1)
            => new SavePedidoDTO
            {
                ClienteId = clienteId,
                Itens = new List<ItemPedidoDTO>()
            };
    }
}
