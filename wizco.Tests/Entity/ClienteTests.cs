using StoreWiz.Entity;
using UserTemplate.Services;
using wizco.Tests.Mocks;
using Xunit;

namespace wizco.Tests.Entity
{
    public class ClienteTests
    {
        private readonly PasswordHasherService _hasher = new PasswordHasherService();

        [Fact]
        public void Construtor_ComSaveClienteDTO_DeveInicializarPropriedadesEAtivarCliente()
        {
            var dto = SaveClienteDTOMock.Valido();

            var cliente = new Cliente(dto, _hasher);

            Assert.Equal(dto.Name, cliente.Name);
            Assert.Equal(dto.Email, cliente.Email);
            Assert.True(cliente.IsActived);
            Assert.NotEqual(dto.Password, cliente.Password);
            Assert.NotEqual(default(System.DateTime), cliente.DataCriacao);
        }

        [Fact]
        public void ChangeClientePassword_DeveTrocarSenhaEAtualizarData()
        {
            var cliente = ClienteMock.Ativo();
            var hashAntigo = cliente.Password;

            cliente.ChangeClientePassword("novaSenha", _hasher);

            Assert.NotEqual(hashAntigo, cliente.Password);
            Assert.NotNull(cliente.DataAtualizacao);
        }
    }
}
