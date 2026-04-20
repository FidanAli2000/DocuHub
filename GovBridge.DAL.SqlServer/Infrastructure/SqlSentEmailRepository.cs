using Domain.Entities;
using GovBridge.DAL.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories; // Interfeysi tanıması üçün

namespace GovBridge.DAL.SqlServer.Infrastructure;

public class SqlSentEmailRepository : ISentEmailRepository
{
    private readonly AppDbContext _context;

    public SqlSentEmailRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(SentEmail sentEmail)
    {
        await _context.SentEmails.AddAsync(sentEmail);
    }

    public void Update(SentEmail sentEmail)
    {
        _context.SentEmails.Update(sentEmail);
    }

    public void Delete(int id)
    {
        var entity = _context.SentEmails.Find(id);
        if (entity != null) _context.SentEmails.Remove(entity);
    }

    public IQueryable<SentEmail> GetAll()
    {
        return _context.SentEmails.AsQueryable();
    }

    public async Task<SentEmail> GetByIdAsync(int id)
    {
        return await _context.SentEmails.FindAsync(id);
    }

    // ƏSASI BUDUR - AuthService bunu axtarır:
    public async Task<SentEmail> GetAsync(string securityKey)
    {
        return await _context.SentEmails
            .FirstOrDefaultAsync(x => x.SecurityKey == securityKey);
    }
}