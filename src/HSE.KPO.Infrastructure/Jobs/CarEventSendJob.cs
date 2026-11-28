using HSE.KPO.Application.Repositories;
using MassTransit;

namespace HSE.KPO.Infrastructure.Jobs;

public class CarEventSendJob
{
    private readonly IBus _bus;
    private readonly IUnitOfWork _unitOfWork;

    public CarEventSendJob(IBus bus, IUnitOfWork unitOfWork)
    {
        _bus = bus;
        _unitOfWork = unitOfWork;
    }

    public async Task SendCarEvent(CancellationToken cancellationToken)
    {
        var carEvents = await _unitOfWork.CarEventRepository.GetCarEvents(cancellationToken);

        foreach (var carEvent in carEvents)
        {
            await _bus.Publish(carEvent, cancellationToken);
            _unitOfWork.CarEventRepository.Remove(carEvent);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}