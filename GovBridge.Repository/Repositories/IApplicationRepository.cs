using Domain.Entities;
namespace Repository.Repositories;

public interface IApplicationRepository
{
    Task CreateAsync(Application application);
    void Update(Application application);
    void Delete(int id);
    IQueryable<Application> GetAll();
    Task<Application> GetByIdAsync(int id);
    IQueryable<Application> GetBySellInvoiceIdAsync(int id);
}