using Microsoft.AspNetCore.Mvc;
using StoreWiz.DTO;
using StoreWiz.Interface;
using StoreWiz.Services;
using UserTemplate.Services;

namespace StoreWiz.Controllers
{
    [ApiController]
    [Route("login")]
    public class LoginController : ControllerBase
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly ITokenService  _tokenService;
        private readonly PasswordHasherService _passwordHasher;

        public LoginController(IClienteRepository clienteRepository, ITokenService tokenService, PasswordHasherService passwordHasher)
        {
            _clienteRepository = clienteRepository;
            _tokenService = tokenService;
            _passwordHasher = passwordHasher;
        }
       
        [HttpPost]
        public IActionResult Authenticate([FromBody ] LoginDTO login)
        {
            var cliente = _clienteRepository.ValidatedCredential(login.Email, login.Password);

            if (cliente == null)
                return NotFound(new { message = "Email or Password invalid" });

            var token = _tokenService.GetToken(cliente);

            cliente.Password = null;

            return Ok(new
            {
                Cliente = cliente,
                Token = token
            });

        }
    }
}
