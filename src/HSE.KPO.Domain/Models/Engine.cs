using System.Text.Json.Serialization;

namespace HSE.KPO.Domain.Models;

public class Engine : IEngine
{
    [JsonConstructor]
    private Engine()
    {
    }
    
    public int Id { get; private set; }

    public Engine(int id)
    {
        Id = id;
    }

    public object Clone()
    {
        return new Engine(Id);
    }
}