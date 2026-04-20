using Domain.Entities;

namespace Repository.Repositories;

public interface IUserRepository
{
    Task RegisterAsync(User user);
    void Update(User user);
    void Delete(int id);
    IQueryable<User> GetAll();
    Task<User> GetByIdAsync(int id);
    Task<User> GetUserByEmailAsync(string email);

    // 🔥 Patron, Handler-in gözlədiyi metod budur:
    Task<User> GetByFinCodeAsync(string fin);
}