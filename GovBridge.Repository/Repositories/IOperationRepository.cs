using Domain.Entities;

namespace Repository.Repositories;

public interface IOperationRepository
{
    // Müəllimin istədiyi süzgəcləmə üçün IQueryable qaytaran metod mütləqdir
    IQueryable<Operation> GetAll();

    Task<Operation> GetByIdAsync(int id);
    Task CreateAsync(Operation operation);
    void Update(Operation operation);
    void Delete(Operation operation);
}