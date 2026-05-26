namespace StoreWiz.DTO
{
    public class SavePedidoDTO
    {
        public int ClienteId { get; set; }
        public List<ItemPedidoDTO> Itens { get; set; } = new List<ItemPedidoDTO>();
    }

    public class ItemPedidoDTO
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}
