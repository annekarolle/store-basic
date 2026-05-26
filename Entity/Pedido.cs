using Microsoft.AspNetCore.Identity;
using StoreWiz.DTO;
using StoreWiz.Enums;
using UserTemplate.Services;

namespace StoreWiz.Entity
{
 
    public class Pedido : Entitys
    {

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public decimal ValorTotal { get; set; }
        public PedidoStatus Status { get; set; }
        public List<ItemPedido> ItensPedido { get; set; }   = new List<ItemPedido>();
   

        public Pedido() { }

        public Pedido(Cliente cliente) 
        {
            ClienteId = cliente.Id;
            Cliente = cliente;
            this.CalcularValorTotal();
            Status = PedidoStatus.Novo;
        }

        public void CalcularValorTotal()
        {
            ValorTotal = ItensPedido.Sum(x => x.PrecoUnitario * x.Quantidade);
        }

        public void AdicionarItem(Produto produto, int quantidade)
        {
            if (Status != PedidoStatus.Novo)
                throw new Exception("Só é possível adicionar itens em pedidos com status Novo.");

            ItensPedido.Add(new ItemPedido
            {
                ProdutoId = produto.Id,
                Produto = produto,
                Quantidade = quantidade,
                PrecoUnitario = produto.Preco
            });

            CalcularValorTotal();
            DataAtualizacao = DateTime.Now;
        }

        public void Pagar()
        {
            Status = PedidoStatus.Pago;
            DataAtualizacao = DateTime.Now;
        }

        public void Cancelar()
        {
            if (Status == PedidoStatus.Pago)
                throw new Exception("Pedido pago não pode ser cancelado");

            Status = PedidoStatus.Cancelado;
            DataCancelamento = DateTime.Now;
        }
    }
}
