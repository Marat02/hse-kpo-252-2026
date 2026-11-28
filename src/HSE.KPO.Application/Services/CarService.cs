using HSE.KPO.Application.Interfaces;
using HSE.KPO.Application.Repositories;
using HSE.KPO.CarAssembly.Public;
using HSE.KPO.Domain.Models;
using MassTransit;

namespace HSE.KPO.Application.Services;

public sealed class CarService : ICarService
{
    private readonly ICarRepository _carRepository;
    private readonly IEngineRepository _engineRepository;
    private readonly IBus _bus;
    
    public CarService(ICarRepository carRepository, IBus bus, IEngineRepository engineRepository)
    {
        _carRepository = carRepository;
        _bus = bus;
        _engineRepository = engineRepository;
    }

    public async Task<Car> CreateCar(int id, CancellationToken cancellationToken)
    {
        var engine = new Engine(id);
        var car = new Car(id, engine);
        
        Console.WriteLine($"Car created with id: {car.Id}");
        var result = _carRepository.AddCar(car);

        await _bus.Publish(new CarCreatedEvent(car.Id), cancellationToken);

        await _engineRepository.SaveChanges(cancellationToken);
        return car;
    }

    public async Task<IReadOnlyCollection<Car>> GetCars(CancellationToken cancellationToken)
    {
        var cars = await _carRepository.GetCars(cancellationToken);
        return cars;
    }

    public async Task<Car> GetCar(int id, CancellationToken cancellationToken)
    {
        var car = await _carRepository.GetCar(id, cancellationToken);
        
        return car ?? throw new Exception("Car not found");
    }

    public async Task<Car> UpdateCar(int id, int color, CancellationToken cancellationToken)
    {
        var car = await _carRepository.GetCar(id, cancellationToken);
        
        if (car == null)
        {
            throw new Exception("Car not found");
        }
        
        car.SetColor(color);

        await _carRepository.SaveChangesAsync(cancellationToken);
        return car;
    }
}