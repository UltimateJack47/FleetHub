using FleetHub.Data.Entities.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FleetHub.Mvc.ViewModels;

public class VehicleViewModel
{
    public int Id { get; set; }

    public int ManufacturerId { get; set; }
    
    [ValidateNever]
    public ManufacturerViewModel? Manufacturer { get; set; }

    public string Model { get; set; } = null!;

    public int YearOfManufacture { get; set; }

    public int Mileage { get; set; }

    public FuelType FuelType { get; set; }

    public BodyType BodyType { get; set; }

    public string LicensePlate { get; set; } = null!;

    public Condition Condition { get; set; }

    public DateTime AddedToInventory { get; set; } = DateTime.UtcNow;

    public string? Notes { get; set; }
}
