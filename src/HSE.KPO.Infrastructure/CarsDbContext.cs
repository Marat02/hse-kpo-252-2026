using HSE.KPO.Application.Models;
using HSE.KPO.CarAssembly.Public;
using HSE.KPO.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace HSE.KPO.Infrastructure;

public class CarsDbContext : DbContext
{
    public DbSet<Car> Cars { get; set; }

    public DbSet<Engine> Engines { get; set; }
    
    public DbSet<CarCreatedEvent> CarCreatedEvents { get; set; }
    
    public DbSet<CarCount> CarCount { get; set; }

    public CarsDbContext(DbContextOptions<CarsDbContext> options) : base(options)
    {
    }
}