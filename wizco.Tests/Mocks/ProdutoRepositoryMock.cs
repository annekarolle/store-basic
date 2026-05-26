using Moq;
using StoreWiz.Entity;
using StoreWiz.Interface;

namespace wizco.Tests.Mocks
{
    public static class ProdutoRepositoryMock
    {
        public static Mock<IRepository<Produto>> Novo() => new Mock<IRepository<Produto>>();

        public static Mock<IRepository<Produto>> ComProduto(Produto produto)
        {
            var mock = new Mock<IRepository<Produto>>();
            mock.Setup(r => r.GetById(It.IsAny<int>())).Returns(produto);
            return mock;
        }
    }
}
