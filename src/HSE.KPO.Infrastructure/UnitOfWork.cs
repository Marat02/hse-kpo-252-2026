using HSE.KPO.Application.Repositories;

namespace HSE.KPO.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly CarsDbContext _dbContext;

    public UnitOfWork(CarsDbContext dbContext, ICarEventRepository carEventRepository, ICarRepository carRepository,
        IEngineRepository engineRepository)
    {
        _dbContext = dbContext;
        CarEventRepository = carEventRepository;
        CarRepository = carRepository;
        EngineRepository = engineRepository;
    }

    public ICarEventRepository CarEventRepository { get; }

    public ICarRepository CarRepository { get; }

    public IEngineRepository EngineRepository { get; }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}