
using GovBridge.DAL.SqlServer.Context;
using GovBridge.Domain.Entities;
using Repository.Repositories;

namespace DAL.SqlServer.Infrastructure;

public class SqlAppFileRepository : BaseSqlRepository, IAppFileRepository
{
    private readonly AppDbContext _context;

    public SqlAppFileRepository(string connectionString, AppDbContext context) : base(connectionString)
    {
        _context = context;
    }

    public async Task UploadAsync(AppFile file) => await _context.AppFiles.AddAsync(file);
    public void Update(AppFile file) => _context.AppFiles.Update(file);
    public void Delete(int id)
    {
        var item = _context.AppFiles.Find(id);
        if (item != null) _context.AppFiles.Remove(item);
    }
    public IQueryable<AppFile> GetAll() => _context.AppFiles;
    public async Task<AppFile> GetByIdAsync(int id) => await _context.AppFiles.FindAsync(id);
}