using Microsoft.AspNetCore.Identity;
using StoreWiz.DTO;
using StoreWiz.Enums;
using UserTemplate.Services;

namespace StoreWiz.Entity
{
  
    public class Cliente : Entitys
    {

        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public PermitionsTypes Permitions { get; set; }
        public bool IsActived { get; set; }



        public Cliente() { }

    
        public Cliente(SaveClienteDTO saveClienteDTO, PasswordHasherService passwordHasher)
        {
            Name = saveClienteDTO.Name;
            Email = saveClienteDTO.Email;
            Password = passwordHasher.HashPassword(saveClienteDTO.Password);
            Permitions = saveClienteDTO.Permitions;
            IsActived = true;
            DataCriacao = DateTime.UtcNow;
        }

        public void DesactiveCliente()
        {
            IsActived = false;
            DataDesativacao = DateTime.Now;
        }

        public void ChangeClientePassword(string NewPassword, PasswordHasherService passwordHasher)
        {
            Password = passwordHasher.HashPassword(NewPassword);
            DataAtualizacao = DateTime.Now;
        }


    }
}
