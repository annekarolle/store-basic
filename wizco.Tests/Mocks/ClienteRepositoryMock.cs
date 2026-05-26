using Moq;
using StoreWiz.Entity;
using StoreWiz.Interface;

namespace wizco.Tests.Mocks
{
    public static class ClienteRepositoryMock
    {
        /// <summary>
        /// Cria um Mock de IClienteRepository sem comportamento pré-configurado.
        /// </summary>
        public static Mock<IClienteRepository> Novo() => new Mock<IClienteRepository>();

        /// <summary>
        /// Mock que retorna o cliente informado quando GetById for chamado com qualquer id.
        /// </summary>
        public static Mock<IClienteRepository> ComCliente(Cliente cliente)
        {
            var mock = new Mock<IClienteRepository>();
            mock.Setup(r => r.GetById(It.IsAny<int>())).Returns(cliente);
            mock.Setup(r => r.GetClienteByEmail(It.IsAny<string>())).Returns(cliente);
            mock.Setup(r => r.IsEmailAlreadyRegistered(It.IsAny<string>())).Returns(false);
            return mock;
        }

        /// <summary>
        /// Mock que retorna true em IsEmailAlreadyRegistered (email duplicado).
        /// </summary>
        public static Mock<IClienteRepository> ComEmailDuplicado()
        {
            var mock = new Mock<IClienteRepository>();
            mock.Setup(r => r.IsEmailAlreadyRegistered(It.IsAny<string>())).Returns(true);
            return mock;
        }
    }
}
