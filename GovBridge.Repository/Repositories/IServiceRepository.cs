using Domain.Entities;
using GovBridge.Domain.Entities;

namespace Repository.Repositories;

public interface IServiceRepository
{
    Task AddAsync(Service service);
    void Update(Service service);
    void Delete(int id);
    IQueryable<Service> GetAll();
    Task<Service> GetByIdAsync(int id);
}