using System.Text.Json;
using System.Text.Json.Serialization;

namespace HSE.KPO.Domain.Models;

public class Car : IProduct, ICar
{
    private readonly IEngine _engine;
    private readonly IWheel[] _wheels;

    [JsonConstructor]
    private Car()
    {
    }
    
    public Car(int id, IWheel[] wheels, IEngine engine)
    {
        Id = id;
        _engine = engine;
        _wheels = wheels;
        Color = 0;
    }
    
    public Car(int id)
    {
        Id = id;
        _wheels = new IWheel[4];
        Color = 0;
    }

    public Car(int id, Engine engine)
    {
        Id = id;
        _wheels = new IWheel[4];
        Color = 0;
        Engine = engine;
    }
    
    public int Id { get; private set; }

    public int Color { get; private set; }

    public int MoveCount { get; private set; } = 0;

    public int DoorsCount { get; private set; } = 4;
    
    public Engine Engine { get; private set; }
    
    public virtual void Move()
    {
        Console.WriteLine("Moving");
        MoveCount++;
    }

    public int SerialNumber { get; }
    
    public void SetColor(int color)
    {
        Color = color;
    }

    public void SetMoveCount(int moveCount)
    {
        MoveCount = moveCount;
    }
}