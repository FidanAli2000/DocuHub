using DAL.SqlServer.UnitOfWork;
using GovBridge.DAL.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repository.Common;

namespace DAL.SqlServer;

public static class DependencyInjection
{
    public static IServiceCollection AddSqlServerServices(this IServiceCollection services, string connectionString)
    {
        // 1. Bu hissə müəlliminin şəklində olan hissədir (Bazanı qoşur)
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        // 2. Bu hissə isə bizim yaratdığımız UnitOfWork-u sistemə tanıdır
        // Müəllimin bunu Program.cs-də yazmışdı, amma burada olması daha səliqəlidir
        services.AddScoped<IUnitOfWork, SqlUnitOfWork>(provider =>
        {
            var context = provider.GetRequiredService<AppDbContext>();
            return new SqlUnitOfWork(connectionString, context);
        });

        return services;
    }
}