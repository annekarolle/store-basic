using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreWiz.DTO;
using StoreWiz.Entity;
using StoreWiz.Enums;
using StoreWiz.Interface;
using StoreWiz.Repository;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace StoreWiz.Controllers
{
    [ApiController]
    [Route("pedidos")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IRepository<Produto> _produtoRepository;
        private readonly ILogger<PedidoController> _logger;

        public PedidoController(
            IPedidoRepository pedidoRepository,
            IRepository<Produto> produtoRepository,
            ILogger<PedidoController> logger)
        {
            _pedidoRepository = pedidoRepository;
            _produtoRepository = produtoRepository;
            _logger = logger;
        }

      
        [HttpPost("savePedido")]
        public IActionResult SavePedido(SavePedidoDTO dto)
        {
            try
            {
                if (dto.Itens == null || dto.Itens.Count == 0)
                {
                    var errorMessage = "O pedido precisa ter ao menos um item.";
                    _logger.LogError(errorMessage);
                    return BadRequest(errorMessage);
                }


                var pedido = new Pedido
                {
                    ClienteId = dto.ClienteId,
                    Status = PedidoStatus.Novo,
                    DataCriacao = DateTime.UtcNow
                };

                foreach (var item in dto.Itens)
                {
                    var produto = _produtoRepository.GetById(item.ProdutoId);

                    if (produto == null)
                    {
                        var errorMessage = $"Produto {item.ProdutoId} não encontrado.";
                        _logger.LogError(errorMessage);
                        return NotFound(errorMessage);
                    }


                    if (produto.Estoque < item.Quantidade)
                    {
                        var errorMessage = $"Estoque insuficiente para o produto {produto.Nome}.";
                        _logger.LogError(errorMessage);
                        return BadRequest(errorMessage);
                    }


                    pedido.ItensPedido.Add(new ItemPedido
                    {
                        ProdutoId = produto.Id,
                        Quantidade = item.Quantidade,
                        PrecoUnitario = produto.Preco
                    });

                    produto.AtualizarEstoque(item.Quantidade);
                    _produtoRepository.Put(produto);
                }

                pedido.CalcularValorTotal();
                _pedidoRepository.Save(pedido);

                _logger.LogWarning($"Pedido criado para cliente {dto.ClienteId}. Total: {pedido.ValorTotal}");
                return Ok(new { pedido.Id, pedido.ValorTotal, pedido.Status });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }
        }

       
        [HttpGet("{id}")]
        public IActionResult GetPedidoById(int id)
        {
            try
            {
                var pedido = _pedidoRepository.GetByIdWithItens(id);

                if (pedido == null)
                {
                    var errorMessage = "Pedido não encontrado!";
                    _logger.LogError(errorMessage);
                    return NotFound(errorMessage);
                }

                return Ok(pedido);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }
        }

           
       
        [HttpPost("{id}/itens")]
        public IActionResult AdicionarItem(int id, [FromBody] ItemPedidoDTO dto)
        {
            try
            {
                var pedido = _pedidoRepository.GetById(id);

                if (pedido == null)
                {
                    var errorMessage = "Pedido não encontrado!";
                    _logger.LogError(errorMessage);
                    return NotFound(errorMessage);
                }

                var produto = _produtoRepository.GetById(dto.ProdutoId);

                if (produto == null)
                {
                    var errorMessage = $"Produto {dto.ProdutoId} não encontrado.";
                    _logger.LogError(errorMessage);
                    return NotFound(errorMessage);
                }

                if (produto.Estoque < dto.Quantidade)
                {
                    var errorMessage = $"Estoque insuficiente para o produto {produto.Nome}.";
                    _logger.LogError(errorMessage);
                    return BadRequest(errorMessage);
                }

                pedido.AdicionarItem(produto, dto.Quantidade);
                produto.AtualizarEstoque(dto.Quantidade);

                _produtoRepository.Put(produto);
                _pedidoRepository.Put(pedido);

                _logger.LogInformation($"Item adicionado ao pedido {pedido.Id}: produto {produto.Id} x{dto.Quantidade}. Novo total: {pedido.ValorTotal}.");

                return Ok(new { pedido.Id, pedido.ValorTotal, ItensCount = pedido.ItensPedido.Count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/pagar")]
        public IActionResult PagarPedido(int id)
        {
            try
            {
                var pedido = _pedidoRepository.GetById(id);

                if (pedido == null)
                {
                    var errorMessage = "Pedido não encontrado!";
                    _logger.LogError(errorMessage);
                    return NotFound(errorMessage);
                }

                var statusAnterior = pedido.Status;
                pedido.Pagar();
                _pedidoRepository.Put(pedido);

                var notificacao = $"Pedido {pedido.Id} alterado: {statusAnterior} -> {pedido.Status} em {pedido.DataAtualizacao}.";
                _logger.LogInformation(notificacao);

                return Ok("Pedido pago com sucesso.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/cancelar")]
        public IActionResult CancelarPedido(int id)
        {
            var pedido = _pedidoRepository.GetById(id);

            if (pedido == null)
            {
                var errorMessage = "Pedido não encontrado!";
                _logger.LogError(errorMessage);
                return NotFound(errorMessage);
            }
            try
            {
                pedido.Cancelar();
                pedido.DataAtualizacao = DateTime.Now;
                _pedidoRepository.Put(pedido);

                var message = $"Pedido cancelado, no dia {pedido.DataAtualizacao}";
                _logger.LogWarning(message);

                return Ok("Pedido cancelado com sucesso.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }
        }      

      
        [Authorize]
        [Authorize(Roles = Permitions.Admin)]
        [HttpGet("getAll")]
        public IActionResult GetAllPedidos([FromQuery] int? page = null, [FromQuery] int? pageSize = null)
        {
            try
            {
                var pedidos = _pedidoRepository.GetAll();

                if (page.HasValue && pageSize.HasValue && pageSize.Value > 0)
                {
                    pedidos = pedidos
                        .Skip((page.Value - 1) * pageSize.Value)
                        .Take(pageSize.Value)
                        .ToList();
                }

                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }
        }


        [Authorize]
        [Authorize(Roles = Permitions.Admin)]
        [HttpGet("getByStatus")]
        public IActionResult GetByStatus([FromQuery] PedidoStatus status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                return Ok(_pedidoRepository.GetByStatus(status, page, pageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }
        }



    }
}
