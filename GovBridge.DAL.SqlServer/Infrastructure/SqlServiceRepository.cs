using GovBridge.DAL.SqlServer.Context;
using Domain.Entities;
using Repository.Repositories;

namespace DAL.SqlServer.Infrastructure;

public class SqlServiceRepository : BaseSqlRepository, IServiceRepository
{
    private readonly AppDbContext _context;

    public SqlServiceRepository(string connectionString, AppDbContext context) : base(connectionString)
    {
        _context = context;
    }

    public async Task AddAsync(Service service) => await _context.Services.AddAsync(service);

    public void Update(Service service) => _context.Services.Update(service);

    public void Delete(int id)
    {
        var item = _context.Services.Find(id);
        if (item != null) _context.Services.Remove(item);
    }

    public IQueryable<Service> GetAll() => _context.Services;

    public async Task<Service> GetByIdAsync(int id) => await _context.Services.FindAsync(id);
}