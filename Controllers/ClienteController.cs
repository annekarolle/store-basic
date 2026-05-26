using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StoreWiz.DTO;
using StoreWiz.Entity;
using StoreWiz.Enums;
using StoreWiz.Interface;
using System.Security.Claims;
using UserTemplate.Services;

[ApiController]
[Route("cliente")]
public class ClienteController : ControllerBase
{
    private IClienteRepository _clienteRepository;
    private readonly ILogger<ClienteController> _logger;
    private readonly PasswordHasherService _passwordHasher;

    public ClienteController(IClienteRepository clienteRepository, ILogger<ClienteController> logger, PasswordHasherService passwordHasher)
    {
        _clienteRepository = clienteRepository;
        _logger = logger;
        _passwordHasher = passwordHasher;
    }



    /// <summary>
    /// Cria um novo cliente.
    /// </summary>
    /// <param name="clienteDTO"></param>
    /// <returns></returns>

    [HttpPost("saveCliente")]
    public IActionResult SaveCliente(SaveClienteDTO clienteDTO)
    {

        if (_clienteRepository.IsEmailAlreadyRegistered(clienteDTO.Email))
        {
            var errorMessage = $"Error: Email {clienteDTO.Email} já esta cadastrado.";
            _logger.LogError(errorMessage);
            return BadRequest(errorMessage);
        }

        _clienteRepository.Save(new Cliente(clienteDTO, _passwordHasher));

        var message = $"Cliente {clienteDTO.Name} created with sucess!";
        _logger.LogWarning(message);
        return Ok(message);
    }

    /// <summary>
    /// Obtém todos os clientes, o método necessita de autenticação e permissão de Administrador
    /// </summary>
    /// <returns></returns>
    /// <response code="200"> Retonar Sucesso</response>
    /// <response code="401"> Não Autenticado</response>
    /// <response code="403"> Ñão Autorizado</response>
    [Authorize]
    [Authorize(Roles = Permitions.Admin)]
    [HttpGet("getAllCliente")]
    public IActionResult GetAllCliente()
    {
        return Ok(_clienteRepository.GetAll());
    }




    /// <summary>
    ///  Obtém todos os clientes, o método necessita de autenticação e permissão de Administrador
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <response code="200"> Retonar Sucesso</response>
    /// <response code="401"> Não Autenticado</response>
    /// <response code="403"> Ñão Autorizado</response>
    /// <response code="404"> Cliente não encontrado</response>
    [Authorize]
    [Authorize(Roles = Permitions.Admin)]
    [HttpGet("getClienteById/{id}")]
    public IActionResult GetClienteById(int id)
    {
        var cliente = _clienteRepository.GetById(id);

        if (cliente == null)
            return NotFound("Cliente não encontrado!");

        return Ok(cliente);
    }


    /// <summary>
    /// Modifica email do cliente, método necessita de autenticação.
    /// </summary>
    /// <param name="id"></param>
    /// <response code="200"> Retonar Sucesso</response>
    /// <response code="401"> Não Autenticado</response>
    /// <response code="404"> Cliente não encontrado</response>
    [Authorize]
    [HttpPatch("changeClienteEmail")]
    public IActionResult ChangeClienteEmail(string newEmail)
    {
        var clienteEmail = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;

        var cliente = _clienteRepository.GetClienteByEmail(clienteEmail);

        if (cliente == null)
        {
            return NotFound("Cliente não encontrado!");
        }
        else
        {
            cliente.Email = newEmail;
            cliente.DataAtualizacao = DateTime.Now;
            _clienteRepository.Put(cliente);

            return Ok("Cliente alterado com sucesso");
        }


    }

    /// <summary>
    /// Modifica a senha do cliente, método necessita de autenticação.
    /// </summary>
    /// <param name="id"></param>
    /// <response code="200"> Retonar Sucesso</response>
    /// <response code="401"> Não Autenticado</response>
    /// <response code="404"> Cliente não encontrado</response>
    [Authorize]
    [HttpPatch("changePassword")]
    public IActionResult ChangePassword(string newPassword)
    {
        var clienteEmail = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;

        var cliente = _clienteRepository.GetClienteByEmail(clienteEmail);

        if (cliente == null)
        {
            return NotFound("Cliente não encontrado!");
        }
        else
        {
            cliente.ChangeClientePassword(newPassword, _passwordHasher);

            return Ok("Senha alterada com sucesso");
        }
    }

    /// <summary>
    /// Deleta cliente, o método necessita de permissão de Administrador.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <response code="200"> Retonar Sucesso</response>
    /// <response code="401"> Não Autenticado</response>
    /// <response code="403"> Ñão Autorizado</response>
    /// <response code="404"> Cliente não encontrado</response>
    [Authorize]
    [Authorize(Roles = Permitions.Admin)]
    [HttpDelete("deleteCliente/{id}")]
    public IActionResult DeleteCliente(int id)
    {

        var cliente = _clienteRepository.GetById(id);

        if (cliente == null)
        {
            return NotFound("Cliente não encontrado!");
        }
        else
        {
            _clienteRepository.Delete(id);
            return Ok("Cliente deletado com sucesso");
        }
    }

    /// <summary>
    /// Desativa cliente, o método necessita de autenticação.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <response code="200"> Retonar Sucesso</response>
    /// <response code="401"> Não Autenticado</response>
    /// <response code="404"> Cliente não encontrado</response>
    [Authorize]
    [HttpDelete("desactiveCliente")]
    public IActionResult DesactiveCliente()
    {
        var clienteEmail = HttpContext.User.FindFirst(ClaimTypes.Email)?.Value;

        var cliente = _clienteRepository.GetClienteByEmail(clienteEmail);

        if (cliente == null)
        {
            return NotFound("Cliente não encontrado ou desativado!");
        }
        else
        {
            cliente.DesactiveCliente();
            return Ok("Cliente deletado com sucesso");
        }

    }




}
