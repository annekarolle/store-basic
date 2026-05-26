using StoreWiz.Entity;

namespace StoreWiz.Interface
{
    public interface IClienteRepository : IRepository<Cliente>
    {

     /// <summary>
     /// Retorna o cliente encontrado com os parametros passados
     /// </summary>
     /// <param Email="Email"></param>
     /// <param password="password"></param>
     /// <returns></returns>
        Cliente ValidatedCredential(string email, string password);


        /// <summary>
        /// Retornar um boleano se o email já esta registrado no banco
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        bool IsEmailAlreadyRegistered(string email);

        /// <summary>
        /// Retorna um cliente com o email informado
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        Cliente GetClienteByEmail(string email);
    }
}
