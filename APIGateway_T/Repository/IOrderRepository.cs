using APIGateway_T.Db;
using APIGateway_T.DTOs;
using APIGateway_T.Models;

namespace APIGateway_T.Repository
{
    public interface IOrderRepository
    {

        Task<List<Order>> GetAllAsync();

        Task<Order?> GetIdByAsync(int id);

        Task AddAsync(Order order);

        Task SaveAsync();


    }
}
