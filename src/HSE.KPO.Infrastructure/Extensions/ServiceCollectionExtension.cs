using Hangfire;
using Hangfire.PostgreSql;
using HSE.KPO.Application.Repositories;
using HSE.KPO.Infrastructure.Jobs;
using HSE.KPO.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HSE.KPO.Infrastructure.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddCarsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CarsDbContext>(t => 
            t.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                .LogTo(Console.WriteLine));
        services.AddScoped<ICarRepository, Repository>();
        services.AddScoped<IEngineRepository, EngineRepository>();
        services.AddScoped<ICarEventRepository, CarEventRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<CarEventSendJob>();
        
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(options =>
                options.UseNpgsqlConnection(configuration.GetConnectionString("DefaultConnection"))));
        
        services.AddHangfireServer();
        services.AddMemoryCache();
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
            options.InstanceName = "KPO";
        });
        
        return services;
    }
}