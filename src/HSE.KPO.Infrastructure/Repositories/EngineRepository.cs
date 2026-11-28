using HSE.KPO.Application.Repositories;
using HSE.KPO.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace HSE.KPO.Infrastructure.Repositories;

public class EngineRepository : IEngineRepository
{
    private readonly CarsDbContext _context;

    public EngineRepository(CarsDbContext context)
    {
        _context = context;
    }

    public Engine Add(Engine engine)
    {
        _context.Engines.Add(engine);
        return engine;
    }

    public async Task<Engine?> Get(int id, CancellationToken cancellationToken)
    {
        var engine = await _context.Engines.Where(t => t.Id == id).FirstOrDefaultAsync(cancellationToken);
        return engine;
    }

    public async Task SaveChanges(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}