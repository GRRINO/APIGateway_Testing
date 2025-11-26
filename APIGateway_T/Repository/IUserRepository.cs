using APIGateway_T.DTOs;
using APIGateway_T.Models;

namespace APIGateway_T.Repository
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);

        Task AddAsync(User user);
        Task SaveAsync();
    }
}
