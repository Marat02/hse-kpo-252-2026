using HSE.KPO.Application.Repositories;
using HSE.KPO.CarAssembly.Public;
using Microsoft.EntityFrameworkCore;

namespace HSE.KPO.Infrastructure.Repositories;

public class CarEventRepository : ICarEventRepository
{
    private readonly CarsDbContext _dbContext;

    public CarEventRepository(CarsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void AddCarCreatedEvent(CarCreatedEvent carCreatedEvent)
    {
        _dbContext.CarCreatedEvents.Add(new CarCreatedEvent(carCreatedEvent.Id, carCreatedEvent.DoorsCount));
    }

    public Task<CarCreatedEvent[]> GetCarEvents(CancellationToken cancellationToken)
    {
        return _dbContext.CarCreatedEvents.ToArrayAsync(cancellationToken);
    }

    public void Remove(CarCreatedEvent carCreatedEvent)
    {
        _dbContext.CarCreatedEvents.Remove(carCreatedEvent);
    }
}