using CorePagination.Paginators.Common;
using FleetHub.Data.Entities;
using FleetHub.Logic.Filters;

namespace FleetHub.Logic.Services;

public interface IVehicleService
{
    Task<Vehicle?> GetVehicleByLicensePlateAsync(string licensePlate);
    Task<Vehicle?> GetVehicleByIdAsync(int id);
    Task<Vehicle?> UpdateVehicleAsync(int id, Vehicle vehicle);
    Task<Vehicle> CreateVehicleAsync(Vehicle vehicle);
    Task<bool> DeleteVehicleAsync(int id);
    Task<PaginationResult<Vehicle>> GetFilteredVehiclesAsync(VehicleFilter filter);
    Task<List<Manufacturer>> SearchManufacturersAsync(string term, int take = 10);
    Task<int> GetFilteredVehiclesCountAsync(VehicleFilter filter);
}
