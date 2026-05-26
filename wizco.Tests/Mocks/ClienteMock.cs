using StoreWiz.Entity;
using UserTemplate.Services;

namespace wizco.Tests.Mocks
{
    public static class ClienteMock
    {
        public static Cliente Ativo(string name = "Ana", string email = "ana@teste.com", string password = "senha123")
        {
            var hasher = new PasswordHasherService();
            return new Cliente(SaveClienteDTOMock.Valido(name, email, password), hasher);
        }
    }
}
