using Domain.Entities;

namespace Repository.Repositories;

public interface IDocumentTypeRepository
{
    Task CreateAsync(DocumentType documentType);
    void Update(DocumentType documentType);
    void Delete(int id);
    IQueryable<DocumentType> GetAll();
    Task<DocumentType> GetByIdAsync(int id);
}