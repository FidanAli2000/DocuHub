using Domain.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace Repository.Repositories;

public interface ISentEmailRepository
{
    // Digər repository-lərinizdə olduğu kimi metodları tək-tək yazırıq:
    Task AddAsync(SentEmail sentEmail);
    void Update(SentEmail sentEmail);
    void Delete(int id);
    IQueryable<SentEmail> GetAll();
    Task<SentEmail> GetByIdAsync(int id);

    // AuthService-ə lazım olan xüsusi metod:
    Task<SentEmail> GetAsync(string securityKey);
}