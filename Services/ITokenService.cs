using StoreWiz.Entity;

namespace StoreWiz.Services
{
    public interface ITokenService
    {
        string GetToken(Cliente cliente);
    }
}
