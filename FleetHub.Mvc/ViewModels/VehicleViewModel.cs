using FleetHub.Data.Entities.Enums;

namespace FleetHub.Mvc.ViewModels;

public class VehicleViewModel
{
    public int Id { get; set; }

    public int ManufacturerId { get; set; }
    
    public ManufacturerViewModel Manufacturer { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int YearOfManufacture { get; set; }

    public int Mileage { get; set; }

    public FuelType FuelType { get; set; }

    public BodyType BodyType { get; set; }

    public string LicensePlate { get; set; } = null!;

    public Condition Condition { get; set; }

    public DateTime AddedToInventory { get; set; } = DateTime.Now;

    public string? Notes { get; set; }
}
