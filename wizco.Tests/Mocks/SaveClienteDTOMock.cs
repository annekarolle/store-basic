using StoreWiz.DTO;
using StoreWiz.Enums;

namespace wizco.Tests.Mocks
{
    public static class SaveClienteDTOMock
    {
        public static SaveClienteDTO Valido(string name = "Ana", string email = "ana@teste.com", string password = "senha123")
            => new SaveClienteDTO
            {
                Name = name,
                Email = email,
                Password = password
            };
    }
}
