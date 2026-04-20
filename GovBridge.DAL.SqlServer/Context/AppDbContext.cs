using Domain.Entities;
using GovBridge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GovBridge.DAL.SqlServer.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppFile> AppFiles { get; set; }
    public DbSet<Application> Applications { get; set; }
    public DbSet<DocumentType> DocumentTypes { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<SentEmail> SentEmails { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Operation> Operations { get; set; }
}