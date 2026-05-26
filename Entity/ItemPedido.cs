using Microsoft.AspNetCore.Identity;
using StoreWiz.DTO;
using StoreWiz.Enums;
using UserTemplate.Services;

namespace StoreWiz.Entity
{
 
    public class ItemPedido : Entitys
    {
        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; }
        public int ProdutoId { get; set; }   
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }     
        public decimal PrecoUnitario { get; set; }
     

        public ItemPedido() { }

     
     
    }
}
