using HSE.KPO.Domain.Models;

namespace HSE.KPO.Application.Repositories;

public interface ICarRepository
{
    public Task<Car> AddCar(Car car, CancellationToken cancellationToken);

    public Task<IReadOnlyCollection<Car>> GetCars(CancellationToken cancellationToken);

    public Task<Car?> GetCar(int id, CancellationToken cancellationToken);

    public Task<int> CarCount(CancellationToken cancellationToken);
}