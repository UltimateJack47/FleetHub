using FleetHub.Data.Entities;
using FleetHub.Mvc.ViewModels;

namespace FleetHub.Mvc.Infrastructure;

public static class MappingExtensions
{
    public static ManufacturerViewModel ToManufacturerViewModel(this Manufacturer manufacturer)
    {
        return new ManufacturerViewModel
        {
            Id = manufacturer.Id,
            Name = manufacturer.Name,
        };
    }
    
    public static Manufacturer ToManufacturer(this ManufacturerViewModel manufacturer)
    {
        return new Manufacturer
        {
            Id = manufacturer.Id,
            Name = manufacturer.Name,
        };
    }
    
    public static Vehicle ToVehicle(this VehicleViewModel vehicle)
    {
        return new Vehicle
        {
            Id = vehicle.Id,
            ManufacturerId = vehicle.ManufacturerId,
            // For create/update we only need ManufacturerId; Manufacturer navigation is optional
            Manufacturer = vehicle.Manufacturer != null ? vehicle.Manufacturer.ToManufacturer() : null!,
            AddedToInventory = vehicle.AddedToInventory,
            BodyType = vehicle.BodyType,
            Condition = vehicle.Condition,
            FuelType = vehicle.FuelType,
            Model = vehicle.Model,
            LicensePlate = vehicle.LicensePlate,
            Mileage = vehicle.Mileage,
            YearOfManufacture = vehicle.YearOfManufacture,
            Notes = vehicle.Notes
        };
    }
    
    public static VehicleViewModel ToVehicleViewModel(this Vehicle vehicle)
    {
        return new VehicleViewModel
        {
            Id = vehicle.Id,
            ManufacturerId = vehicle.ManufacturerId,
            Manufacturer = vehicle.Manufacturer.ToManufacturerViewModel(),
            AddedToInventory = vehicle.AddedToInventory,
            BodyType = vehicle.BodyType,
            Condition = vehicle.Condition,
            FuelType = vehicle.FuelType,
            Model = vehicle.Model,
            LicensePlate = vehicle.LicensePlate,
            Mileage = vehicle.Mileage,
            YearOfManufacture = vehicle.YearOfManufacture,
            Notes = vehicle.Notes
        };
    }
}
