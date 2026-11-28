using HSE.KPO.Domain.Models;

namespace HSE.KPO.Application.Repositories;

public interface IEngineRepository
{
    public Engine Add(Engine engine);
    
    public Task<Engine?> Get(int id, CancellationToken cancellationToken);
    
    public Task SaveChanges(CancellationToken cancellationToken);
}