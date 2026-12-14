using System.Text.Json;
using HSE.KPO.Application.Repositories;
using HSE.KPO.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace HSE.KPO.Infrastructure.Repositories;

public class Repository : ICarRepository
{
    private readonly CarsDbContext _context;
    private readonly IDistributedCache _distributedCache;

    public Repository(CarsDbContext context, IDistributedCache distributedCache)
    {
        _context = context;
        _distributedCache = distributedCache;
    }

    public async Task<IReadOnlyCollection<Car>> GetCars(CancellationToken cancellationToken)
    {
        var cars = await _context.Cars.Include(t => t.Engine).ToArrayAsync(cancellationToken);
        return cars;
    }

    public async Task<Car?> GetCar(int id, CancellationToken cancellationToken)
    {
        var carString = await _distributedCache.GetStringAsync(id.ToString(), cancellationToken);
        if (carString is not null)
        {
            return JsonSerializer.Deserialize<Car>(carString);
        }

        var car = await _context.Cars.Where(t => t.Id == id).FirstOrDefaultAsync(cancellationToken);
        if (car is not null)
        {
            await _distributedCache.SetStringAsync(id.ToString(), JsonSerializer.Serialize(car), cancellationToken);
        }

        return car;
    }

    public async Task<Car?> GetCar(int id, int moveCount, CancellationToken cancellationToken)
    {
        var car = await _context.Cars.Where(t => t.Id == id && t.MoveCount == moveCount)
            .FirstOrDefaultAsync(cancellationToken);
        return car;
    }

    public async Task<Car> AddCar(Car car, CancellationToken cancellationToken)
    {
        _context.Cars.Add(car);
        var carCount = await _context.CarCount.SingleAsync(cancellationToken);
        carCount.Count++;
        
        return car;
    }

    public async Task<int> CarCount(CancellationToken cancellationToken)
    {
        return (await _context.CarCount.SingleAsync(cancellationToken)).Count;
    }
}