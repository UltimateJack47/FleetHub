using FleetHub.Common;
using FleetHub.Data.Entities.Enums;

namespace FleetHub.Logic.Filters;

public class VehicleFilter : BaseFilter<VehicleSort>
{
    public int? ManufacturerId { get; set; }

    public List<int> ManufacturerIds { get; set; } = [];
    
    public string? Model { get; set; }

    public FuelType? FuelType { get; set; }

    public BodyType? BodyType { get; set; }

    public Condition? Condition { get; set; }

    public DateTimeRange? AddedToInventoryRange { get; set; }
    
    public NumberRange? YearOfManufactureRange { get; set; }

    public NumberRange? MileageRange { get; set; }
}

public enum VehicleSort
{
    Model,
    ManufacturerId,
    FuelType,
    BodyType,
    Condition,
    AddedToInventory,
    YearOfManufacture,
    Mileage
}
