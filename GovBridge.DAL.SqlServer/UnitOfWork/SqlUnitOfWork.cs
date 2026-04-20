using DAL.SqlServer.Infrastructure;
using GovBridge.DAL.SqlServer.Context;
using GovBridge.DAL.SqlServer.Infrastructure;
using Repository.Common;
using Repository.Repositories;

namespace DAL.SqlServer.UnitOfWork;

public class SqlUnitOfWork : IUnitOfWork
{
    private readonly string _connectionString;
    private readonly AppDbContext _context;

    public SqlUnitOfWork(string connectionString, AppDbContext context)
    {
        _connectionString = connectionString;
        _context = context;
    }

    // 1. Private field əlavə et
    private IUserRepository _userRepository;
    private IOperationRepository _operationRepository; // 🔥 Yeni
    private IApplicationRepository _applicationRepository;
    private IDocumentTypeRepository _documentTypeRepository;
    private IAppFileRepository _appFileRepository;
    private IServiceRepository _serviceRepository;
    private ISentEmailRepository _sentEmailRepository;

    // 2. Public Property (Müəllimin stili - Lazy Loading)
    public IUserRepository UserRepository => _userRepository ??= new SqlUserRepository(_connectionString, _context);

    // 🔥 Patron, müraciətlər üçün mühərrik buradır:
    public IOperationRepository OperationRepository => _operationRepository ??= new SqlOperationRepository(_connectionString, _context);

    public IApplicationRepository ApplicationRepository => _applicationRepository ??= new SqlApplicationRepository(_context);
    public IDocumentTypeRepository DocumentTypeRepository => _documentTypeRepository ??= new SqlDocumentTypeRepository(_connectionString, _context);
    public IAppFileRepository AppFileRepository => _appFileRepository ??= new SqlAppFileRepository(_connectionString, _context);
    public IServiceRepository ServiceRepository => _serviceRepository ??= new SqlServiceRepository(_connectionString, _context);
    public ISentEmailRepository SentEmailRepository => _sentEmailRepository ??= new SqlSentEmailRepository(_context);

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}