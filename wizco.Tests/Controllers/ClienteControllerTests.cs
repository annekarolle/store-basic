using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UserTemplate.Services;
using wizco.Tests.Mocks;
using Xunit;

namespace wizco.Tests.Controllers
{
    public class ClienteControllerTests
    {
        private readonly Mock<ILogger<ClienteController>> _logger = new Mock<ILogger<ClienteController>>();
        private readonly PasswordHasherService _hasher = new PasswordHasherService();

        [Fact]
        public void SaveCliente_QuandoEmailJaCadastrado_DeveRetornarBadRequest()
        {
            var repoMock = ClienteRepositoryMock.ComEmailDuplicado();
            var controller = new ClienteController(repoMock.Object, _logger.Object, _hasher);

            var resultado = controller.SaveCliente(SaveClienteDTOMock.Valido());

            Assert.IsType<BadRequestObjectResult>(resultado);
            repoMock.Verify(r => r.Save(It.IsAny<StoreWiz.Entity.Cliente>()), Times.Never);
        }

        [Fact]
        public void SaveCliente_QuandoDadosValidos_DeveChamarSaveNoRepositorioERetornarOk()
        {
            var repoMock = ClienteRepositoryMock.Novo();
            repoMock.Setup(r => r.IsEmailAlreadyRegistered(It.IsAny<string>())).Returns(false);
            var controller = new ClienteController(repoMock.Object, _logger.Object, _hasher);

            var resultado = controller.SaveCliente(SaveClienteDTOMock.Valido());

            Assert.IsType<OkObjectResult>(resultado);
            repoMock.Verify(r => r.Save(It.IsAny<StoreWiz.Entity.Cliente>()), Times.Once);
        }
    }
}
