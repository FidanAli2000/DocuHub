using Dapper;
using Domain.Entities;
using GovBridge.DAL.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories;

namespace DAL.SqlServer.Infrastructure;

// BaseSqlRepository-dən törəyir
public class SqlOperationRepository : BaseSqlRepository, IOperationRepository
{
    private readonly AppDbContext _context;

    // KONSTRUKTOR: Konstruktorun işləməsi üçün BaseSqlRepository-yə string ötürülür
    public SqlOperationRepository(string connectionString, AppDbContext context) : base(connectionString)
    {
        _context = context;
    }

    public IQueryable<Operation> GetAll()
    {
        // System.Linq sayəsində Where və AsNoTracking işləyəcək
        return _context.Operations
            .Where(x => x.IsDeleted == false)
            .AsNoTracking();
    }

    public async Task<Operation> GetByIdAsync(int id)
    {
        var sql = @"SELECT * FROM Operations WHERE Id = @id AND IsDeleted = 0";

        // BaseSqlRepository-dən gələn OpenConnection metodu istifadə olunur
        using var con = OpenConnection();
        return await con.QueryFirstOrDefaultAsync<Operation>(sql, new { id });
    }

    public async Task CreateAsync(Operation operation)
    {
        await _context.Operations.AddAsync(operation);
    }

    public void Update(Operation operation)
    {
        _context.Operations.Update(operation);
    }

    public void Delete(Operation operation)
    {
        // Bazadan tam silmirik, sadəcə işarələyirik (Soft Delete)
        operation.IsDeleted = true;
        _context.Operations.Update(operation);
    }
}