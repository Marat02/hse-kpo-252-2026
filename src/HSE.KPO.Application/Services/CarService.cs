using HSE.KPO.Application.Interfaces;
using HSE.KPO.Application.Repositories;
using HSE.KPO.CarAssembly.Public;
using HSE.KPO.Domain.Models;

namespace HSE.KPO.Application.Services;

public sealed class CarService : ICarService
{
    private readonly IUnitOfWork _unitOfWork;

    public CarService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Car> CreateCar(int id, CancellationToken cancellationToken)
    {
        var engine = new Engine(id);
        var car = new Car(id, engine);

        Console.WriteLine($"Car created with id: {car.Id}");
        _unitOfWork.CarRepository.AddCar(car);

        _unitOfWork.CarEventRepository.AddCarCreatedEvent(new CarCreatedEvent(car.Id, car.DoorsCount));
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return car;
    }

    public async Task<IReadOnlyCollection<Car>> GetCars(CancellationToken cancellationToken)
    {
        var cars = await _unitOfWork.CarRepository.GetCars(cancellationToken);
        return cars;
    }

    public async Task<Car> GetCar(int id, CancellationToken cancellationToken)
    {
        var car = await _unitOfWork.CarRepository.GetCar(id, cancellationToken);

        return car ?? throw new Exception("Car not found");
    }

    public async Task<Car> UpdateCar(int id, int color, CancellationToken cancellationToken)
    {
        var car = await _unitOfWork.CarRepository.GetCar(id, cancellationToken);

        if (car == null)
        {
            throw new Exception("Car not found");
        }

        car.SetColor(color);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return car;
    }
}