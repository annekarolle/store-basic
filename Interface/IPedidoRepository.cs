using StoreWiz.Entity;
using StoreWiz.Enums;

namespace StoreWiz.Interface
{
    public interface IPedidoRepository : IRepository<Pedido>
    {
        /// <summary>
        /// Retorna os pedidos com o status informado, paginados.
        /// </summary>
        IList<Pedido> GetByStatus(PedidoStatus status, int page, int pageSize);

        /// <summary>
        /// Retorna o pedido com a lista de itens (e produtos) carregada.
        /// </summary>
        Pedido? GetByIdWithItens(int id);
    }
}
