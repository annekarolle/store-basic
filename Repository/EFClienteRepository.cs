using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StoreWiz.Entity;
using StoreWiz.Interface;
using StoreWiz.Services;
using System.Linq;
using UserTemplate.Services;

namespace StoreWiz.Repository
{
    public class EFClienteRepository : EFRepository<Cliente>, IClienteRepository
    {
        private readonly PasswordHasherService _passwordHasher;

        public EFClienteRepository(ApplicationDbContext context, PasswordHasherService passwordHasher) : base(context)
        {
            _passwordHasher = passwordHasher;
        }


        /// <summary>
        /// Faz a verificação das credenciais passadas e retorna o cliente.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public Cliente ValidatedCredential(string email, string password)
        {
            var cliente = _context.Cliente.FirstOrDefault(cliente => cliente.Email == email);

            bool isValidCredentials = _passwordHasher.VerifyPassword(cliente.Password, password);
                if(isValidCredentials)
                {
                return cliente;
                }

            return null;
        }


        /// <summary>
        /// Faz a verificação se o email já esta registrado
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public bool IsEmailAlreadyRegistered(string email)
        {
            var cliente = _context.Cliente.FirstOrDefault(cliente => cliente.Email == email);

            if (cliente == null)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        /// <summary>
        /// Faz a verificação se o email já esta registrado
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public Cliente GetClienteByEmail(string email)
        {
            var cliente = _context.Cliente.FirstOrDefault(cliente => cliente.Email == email && cliente.IsActived == true);

            return cliente ?? throw new ArgumentException("Cliente não encontrado!");
        }

    }
}
