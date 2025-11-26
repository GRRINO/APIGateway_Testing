using APIGateway_T.Db;
using APIGateway_T.Models;
using Microsoft.EntityFrameworkCore;

namespace APIGateway_T.Repository
{
    public class UserRepository:IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db) => _db = db;

        public Task<List<User>> GetAllAsync() =>
            _db.Users.ToListAsync();

        public Task<User?> GetByIdAsync(int id) =>
            _db.Users.FindAsync(id).AsTask();

        public Task AddAsync(User user) =>
            _db.Users.AddAsync(user).AsTask();

        public Task SaveAsync() =>
            _db.SaveChangesAsync();
    }
}
