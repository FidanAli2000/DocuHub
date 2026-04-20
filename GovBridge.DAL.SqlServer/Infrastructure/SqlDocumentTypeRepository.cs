using GovBridge.DAL.SqlServer.Context;
using Domain.Entities;
using Repository.Repositories;

namespace DAL.SqlServer.Infrastructure;

public class SqlDocumentTypeRepository : BaseSqlRepository, IDocumentTypeRepository
{
    private readonly AppDbContext _context;

    public SqlDocumentTypeRepository(string connectionString, AppDbContext context) : base(connectionString)
    {
        _context = context;
    }

    public async Task CreateAsync(DocumentType documentType) => await _context.DocumentTypes.AddAsync(documentType);
    public void Update(DocumentType documentType) => _context.DocumentTypes.Update(documentType);
    public void Delete(int id)
    {
        var item = _context.DocumentTypes.Find(id);
        if (item != null) _context.DocumentTypes.Remove(item);
    }
    public IQueryable<DocumentType> GetAll() => _context.DocumentTypes;
    public async Task<DocumentType> GetByIdAsync(int id) => await _context.DocumentTypes.FindAsync(id);
}