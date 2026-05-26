using System.Collections.Generic;
using Moq;
using StoreWiz.Entity;
using StoreWiz.Enums;
using StoreWiz.Interface;

namespace wizco.Tests.Mocks
{
    public static class PedidoRepositoryMock
    {
        /// <summary>
        /// Mock de IPedidoRepository sem comportamento pré-configurado.
        /// </summary>
        public static Mock<IPedidoRepository> Novo() => new Mock<IPedidoRepository>();

        /// <summary>
        /// Mock que retorna o pedido informado quando GetById/GetByIdWithItens for chamado.
        /// </summary>
        public static Mock<IPedidoRepository> ComPedido(Pedido pedido)
        {
            var mock = new Mock<IPedidoRepository>();
            mock.Setup(r => r.GetById(It.IsAny<int>())).Returns(pedido);
            mock.Setup(r => r.GetByIdWithItens(It.IsAny<int>())).Returns(pedido);
            return mock;
        }

        /// <summary>
        /// Mock que retorna a lista informada quando GetByStatus for chamado.
        /// </summary>
        public static Mock<IPedidoRepository> ComPedidosPorStatus(IList<Pedido> pedidos)
        {
            var mock = new Mock<IPedidoRepository>();
            mock.Setup(r => r.GetByStatus(It.IsAny<PedidoStatus>(), It.IsAny<int>(), It.IsAny<int>()))
                .Returns(pedidos);
            return mock;
        }
    }
}
