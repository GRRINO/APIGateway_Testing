using APIGateway_T.Db;
using APIGateway_T.Models;
using Microsoft.EntityFrameworkCore;

namespace APIGateway_T.Repository
{
    public class OrderRepository:IOrderRepository
    {
        private readonly AppDbContext _db;

        public OrderRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<Order>> GetAllAsync()=> _db.Orders.ToListAsync();

        public Task<Order?> GetIdByAsync(int id)=> _db.Orders.FindAsync(id).AsTask();

        public async Task AddAsync(Order order)=> _db.Orders.AddAsync(order).AsTask();
        public Task SaveAsync()=> _db.SaveChangesAsync();
    }
}
