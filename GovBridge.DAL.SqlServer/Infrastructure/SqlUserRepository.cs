using Dapper;
using Domain.Entities;
using GovBridge.DAL.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories;

namespace DAL.SqlServer.Infrastructure;

public class SqlUserRepository : BaseSqlRepository, IUserRepository
{
    private readonly AppDbContext _context;

    public SqlUserRepository(string connectionString, AppDbContext context) : base(connectionString)
    {
        _context = context;
    }

    public void Delete(int id)
    {
        var currentUser = _context.Users.FirstOrDefault(x => x.Id == id);
        if (currentUser != null)
        {
            currentUser.IsDeleted = true;
        }
    }

    public IQueryable<User> GetAll()
    {
        return _context.Users.Where(x => x.IsDeleted == false).AsNoTracking();
    }

    public async Task<User> GetByIdAsync(int id)
    {
        var sql = @"SELECT * FROM Users WHERE Id = @id AND IsDeleted = 0";
        using var con = OpenConnection();
        return await con.QueryFirstOrDefaultAsync<User>(sql, new { id });
    }

    public async Task<User> GetUserByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(x => x.Email == email && x.IsDeleted == false);
    }

    public async Task RegisterAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }
    // SqlUserRepository.cs daxilinə bu metodu əlavə et:

    public async Task<User> GetByFinCodeAsync(string fin)
    {
        // Müəllimin dediyi o "süzgəc" məntiqi: 
        // Həm FİN kod eyni olmalı, həm də silinməmiş (IsDeleted = false) olmalıdır.
        return await _context.Users
            .FirstOrDefaultAsync(x => x.FinCode == fin && x.IsDeleted == false);
    }
}