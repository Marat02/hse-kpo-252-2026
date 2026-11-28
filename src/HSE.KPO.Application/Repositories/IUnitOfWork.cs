namespace HSE.KPO.Application.Repositories;

public interface IUnitOfWork
{
    ICarEventRepository CarEventRepository { get; }
    
    ICarRepository CarRepository { get; }
    
    IEngineRepository EngineRepository { get; }
    
    Task SaveChangesAsync(CancellationToken cancellationToken);
}