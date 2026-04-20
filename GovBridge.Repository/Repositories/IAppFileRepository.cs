using GovBridge.Domain.Entities;

namespace Repository.Repositories;

public interface IAppFileRepository
{
    Task UploadAsync(AppFile file);
    void Update(AppFile file);
    void Delete(int id);
    IQueryable<AppFile> GetAll();
    Task<AppFile> GetByIdAsync(int id);
}