using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using StoreWiz.Controllers;
using StoreWiz.Entity;
using StoreWiz.Enums;
using wizco.Tests.Mocks;
using Xunit;

namespace wizco.Tests.Controllers
{
    public class PedidoControllerTests
    {
        private readonly Mock<ILogger<PedidoController>> _logger = new Mock<ILogger<PedidoController>>();

        // ---------- GetPedidoById ----------

        [Fact]
        public void GetPedidoById_QuandoExiste_DeveRetornarOkComPedido()
        {
            var pedido = PedidoMock.ComItens();
            var pedidoRepo = PedidoRepositoryMock.ComPedido(pedido);
            var produtoRepo = ProdutoRepositoryMock.Novo();
            var controller = new PedidoController(pedidoRepo.Object, produtoRepo.Object, _logger.Object);

            var resultado = controller.GetPedidoById(pedido.Id);

            var ok = Assert.IsType<OkObjectResult>(resultado);
            Assert.Same(pedido, ok.Value);
            pedidoRepo.Verify(r => r.GetByIdWithItens(pedido.Id), Times.Once);
        }

        [Fact]
        public void GetPedidoById_QuandoNaoExiste_DeveRetornarNotFound()
        {
            var pedidoRepo = PedidoRepositoryMock.Novo();
            pedidoRepo.Setup(r => r.GetByIdWithItens(It.IsAny<int>())).Returns((Pedido?)null);
            var controller = new PedidoController(pedidoRepo.Object, ProdutoRepositoryMock.Novo().Object, _logger.Object);

            var resultado = controller.GetPedidoById(999);

            Assert.IsType<NotFoundObjectResult>(resultado);
        }

        // ---------- GetByStatus ----------

        [Fact]
        public void GetByStatus_DeveRetornarOkComListaDoRepositorio()
        {
            var pedidos = new List<Pedido> { PedidoMock.Novo(1), PedidoMock.Novo(2) };
            var pedidoRepo = PedidoRepositoryMock.ComPedidosPorStatus(pedidos);
            var controller = new PedidoController(pedidoRepo.Object, ProdutoRepositoryMock.Novo().Object, _logger.Object);

            var resultado = controller.GetByStatus(PedidoStatus.Novo, page: 1, pageSize: 10);

            var ok = Assert.IsType<OkObjectResult>(resultado);
            Assert.Same(pedidos, ok.Value);
            pedidoRepo.Verify(r => r.GetByStatus(PedidoStatus.Novo, 1, 10), Times.Once);
        }

        // ---------- SavePedido ----------

        [Fact]
        public void SavePedido_QuandoDadosValidos_DeveChamarSaveERetornarOk()
        {
            var produto = ProdutoMock.Disponivel();
            var pedidoRepo = PedidoRepositoryMock.Novo();
            var produtoRepo = ProdutoRepositoryMock.ComProduto(produto);
            var controller = new PedidoController(pedidoRepo.Object, produtoRepo.Object, _logger.Object);

            var resultado = controller.SavePedido(SavePedidoDTOMock.Valido(produtoId: produto.Id, quantidade: 2));

            Assert.IsType<OkObjectResult>(resultado);
            pedidoRepo.Verify(r => r.Save(It.IsAny<Pedido>()), Times.Once);
            produtoRepo.Verify(r => r.Put(It.IsAny<Produto>()), Times.Once);
        }

        [Fact]
        public void SavePedido_QuandoSemItens_DeveRetornarBadRequestENaoChamarSave()
        {
            var pedidoRepo = PedidoRepositoryMock.Novo();
            var controller = new PedidoController(pedidoRepo.Object, ProdutoRepositoryMock.Novo().Object, _logger.Object);

            var resultado = controller.SavePedido(SavePedidoDTOMock.SemItens());

            Assert.IsType<BadRequestObjectResult>(resultado);
            pedidoRepo.Verify(r => r.Save(It.IsAny<Pedido>()), Times.Never);
        }

        [Fact]
        public void SavePedido_QuandoProdutoNaoExiste_DeveRetornarNotFound()
        {
            var pedidoRepo = PedidoRepositoryMock.Novo();
            var produtoRepo = ProdutoRepositoryMock.Novo();
            produtoRepo.Setup(r => r.GetById(It.IsAny<int>())).Returns((Produto?)null);
            var controller = new PedidoController(pedidoRepo.Object, produtoRepo.Object, _logger.Object);

            var resultado = controller.SavePedido(SavePedidoDTOMock.Valido());

            Assert.IsType<NotFoundObjectResult>(resultado);
            pedidoRepo.Verify(r => r.Save(It.IsAny<Pedido>()), Times.Never);
        }

        [Fact]
        public void SavePedido_QuandoEstoqueInsuficiente_DeveRetornarBadRequest()
        {
            var produto = ProdutoMock.SemEstoque();
            var pedidoRepo = PedidoRepositoryMock.Novo();
            var produtoRepo = ProdutoRepositoryMock.ComProduto(produto);
            var controller = new PedidoController(pedidoRepo.Object, produtoRepo.Object, _logger.Object);

            var resultado = controller.SavePedido(SavePedidoDTOMock.Valido(produtoId: produto.Id, quantidade: 5));

            Assert.IsType<BadRequestObjectResult>(resultado);
            pedidoRepo.Verify(r => r.Save(It.IsAny<Pedido>()), Times.Never);
        }
    }
}
