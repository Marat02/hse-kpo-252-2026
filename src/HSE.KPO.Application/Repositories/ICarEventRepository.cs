using HSE.KPO.CarAssembly.Public;

namespace HSE.KPO.Application.Repositories;

public interface ICarEventRepository
{
    public void AddCarCreatedEvent(CarCreatedEvent carCreatedEvent);
    
    public Task<CarCreatedEvent[]> GetCarEvents(CancellationToken cancellationToken);
    
    public void Remove(CarCreatedEvent carCreatedEvent);
}