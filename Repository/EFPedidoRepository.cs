using Microsoft.EntityFrameworkCore;
using StoreWiz.Entity;
using StoreWiz.Enums;
using StoreWiz.Interface;

namespace StoreWiz.Repository
{
    public class EFPedidoRepository : EFRepository<Pedido>, IPedidoRepository
    {
        public EFPedidoRepository(ApplicationDbContext context) : base(context)
        {
        }

        public IList<Pedido> GetByStatus(PedidoStatus status, int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            return _dbSet
                .Where(p => p.Status == status)
                .OrderByDescending(p => p.DataCriacao)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public Pedido? GetByIdWithItens(int id)
        {
            return _dbSet
                .Include(p => p.ItensPedido)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefault(p => p.Id == id);
        }
    }
}
