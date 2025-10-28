namespace FleetHub.Data.Entities;

public class Manufacturer
{
    public int Id { get; set; }
    
    public string Name { get; set; } = null!;
    
    public virtual List<Vehicle> Vehicles { get; set; } = [];
}
