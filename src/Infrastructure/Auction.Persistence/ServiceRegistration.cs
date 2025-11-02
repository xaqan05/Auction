using Auction.Persistence.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Auction.Persistence;
public static class ServiceRegistration
{
    public static IServiceCollection AddBlServices(this IServiceCollection services,IConfiguration configuration)
    {
        return services.AddServices(configuration);
    }

    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }

    public static IServiceCollection AddMsSqlServer(this IServiceCollection services,string connStr)
    {
        services.AddSqlServer<AppDbContext>(connStr);

        return services;
    }
}
