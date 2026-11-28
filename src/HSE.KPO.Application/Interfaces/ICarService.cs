using HSE.KPO.Domain.Models;

namespace HSE.KPO.Application.Interfaces;

public interface ICarService
{
    Task<Car> CreateCar(int id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Car>> GetCars(CancellationToken cancellationToken);

    Task<Car> GetCar(int id, CancellationToken cancellationToken);
    
    Task<Car> UpdateCar(int id, int color, CancellationToken cancellationToken);
}