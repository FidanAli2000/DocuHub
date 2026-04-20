using GovBridge.DAL.SqlServer.Context;
using Domain.Entities;
using Repository.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DAL.SqlServer.Infrastructure;

public class SqlApplicationRepository : IApplicationRepository
{
    private readonly AppDbContext _context;

    public SqlApplicationRepository(AppDbContext context)
    {
        _context = context;
    }

    // 1. Yeni müraciət yaratmaq
    public async Task CreateAsync(Application application)
    {
        await _context.Applications.AddAsync(application);
    }

    // 2. Müraciəti silmək (Soft Delete məntiqi ilə)
    public void Delete(int id)
    {
        var currentApplication = _context.Applications.FirstOrDefault(x => x.Id == id);
        if (currentApplication != null)
        {
            currentApplication.IsDeleted = true;
            currentApplication.DeletedDate = DateTime.Now;
        }
    }

    // 3. Bütün silinməmiş müraciətləri gətirmək
    public IQueryable<Application> GetAll()
    {
        return _context.Applications
            .Where(i => i.IsDeleted == false)
            .AsNoTracking();
    }

    // 4. ID-yə görə tək bir müraciəti tapmaq
    public async Task<Application> GetByIdAsync(int id)
    {
        return await _context.Applications
            .Include(x => x.Details) // Detalları (ApplicationDetail) mütləq gətiririk
            .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == false);
    }

    // 5. Müəllimin istədiyi o məşhur "Geri Qaytarma" metodu (Validator üçün)
    public IQueryable<Application> GetBySellInvoiceIdAsync(int id)
    {
        return _context.Applications
            .Where(i => i.IsDeleted == false && i.SellApplicationId == id)
            .Include(x => x.Details) // Validatorun hesablama aparması üçün vacibdir
            .AsNoTracking();
    }

    // 6. Müraciəti yeniləmək
    public void Update(Application application)
    {
        application.UpdatedDate = DateTime.Now;
        _context.Applications.Update(application);
    }
}