using FleetHub.Data.Entities;
using FleetHub.Logic.Filters;

namespace FleetHub.Logic.Services;

public interface IVehicleService
{
    Task<Vehicle?> GetVehicleByLicensePlateAsync(string licensePlate);
    Task<Vehicle?> GetVehicleByIdAsync(int id);
    Task<Vehicle?> UpdateVehicleAsync(int id, Vehicle vehicle);
    Task<List<Vehicle>> GetAllVehiclesAsync(VehicleFilter filter);
}
