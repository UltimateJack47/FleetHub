using CorePagination.Extensions;
using CorePagination.Paginators.Common;
using FleetHub.Common;
using FleetHub.Data;
using FleetHub.Data.Entities;
using FleetHub.Logic.Filters;
using Microsoft.EntityFrameworkCore;

namespace FleetHub.Logic.Services;

public class VehicleService(AppDbContext dbContext) : IVehicleService
{
    public async Task<Vehicle?> GetVehicleByLicensePlateAsync(string licensePlate)
    {
        return await dbContext.Vehicles.Include(x => x.Manufacturer).FirstOrDefaultAsync(x =>
            EF.Functions.ILike(x.LicensePlate.ToLower(), licensePlate.ToLower()));
    }

    public async Task<Vehicle?> GetVehicleByIdAsync(int id)
    {
        return await dbContext.Vehicles.Include(x => x.Manufacturer).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Vehicle?> UpdateVehicleAsync(int id, Vehicle vehicle)
    {
        var dbEntity = await dbContext.Vehicles.FirstOrDefaultAsync(x => x.Id == id);
        if (dbEntity == null)
        {
            return null;
        }

        dbContext.Entry(dbEntity).CurrentValues.SetValues(vehicle);
        await dbContext.SaveChangesAsync();
        return dbEntity;
    }

    public async Task<Vehicle> CreateVehicleAsync(Vehicle vehicle)
    {
        dbContext.Vehicles.Add(vehicle);
        await dbContext.SaveChangesAsync();
        return vehicle;
    }

    public async Task<bool> DeleteVehicleAsync(int id)
    {
        var entity = await dbContext.Vehicles.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;
        dbContext.Vehicles.Remove(entity);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<List<Manufacturer>> SearchManufacturersAsync(string term, int take = 10)
    {
        term = term?.Trim() ?? string.Empty;
        var query = dbContext.Manufacturers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(term))
        {
            var pattern = "%" + term + "%";
            query = query.Where(m => EF.Functions.ILike(m.Name, pattern));
        }
        return await query.OrderBy(m => m.Name).Take(take).ToListAsync();
    }

    public async Task<int> GetFilteredVehiclesCountAsync(VehicleFilter filter)
    {
        var query = GetFilteredVehiclesQuery(filter);
        return await query.CountAsync();
    }

    public async Task<PaginationResult<Vehicle>> GetFilteredVehiclesAsync(VehicleFilter filter)
    {
        var query = GetFilteredVehiclesQuery(filter);

        if (filter.OrderDirection.HasValue && filter.OrderBy != null)
        {
            var direction = filter.OrderDirection.Value;

            switch (filter.OrderBy)
            {
                case VehicleSort.Model:
                    query = direction == OrderDirection.Ascending
                        ? query.OrderBy(x => x.Model)
                        : query.OrderByDescending(x => x.Model);
                    break;

                case VehicleSort.ManufacturerId:
                    query = direction == OrderDirection.Ascending
                        ? query.OrderBy(x => x.Manufacturer.Name)
                        : query.OrderByDescending(x => x.Manufacturer.Name);
                    break;

                case VehicleSort.FuelType:
                    query = direction == OrderDirection.Ascending
                        ? query.OrderBy(x => x.FuelType)
                        : query.OrderByDescending(x => x.FuelType);
                    break;

                case VehicleSort.BodyType:
                    query = direction == OrderDirection.Ascending
                        ? query.OrderBy(x => x.BodyType)
                        : query.OrderByDescending(x => x.BodyType);
                    break;

                case VehicleSort.Condition:
                    query = direction == OrderDirection.Ascending
                        ? query.OrderBy(x => x.Condition)
                        : query.OrderByDescending(x => x.Condition);
                    break;

                case VehicleSort.AddedToInventory:
                    query = direction == OrderDirection.Ascending
                        ? query.OrderBy(x => x.AddedToInventory)
                        : query.OrderByDescending(x => x.AddedToInventory);
                    break;

                case VehicleSort.YearOfManufacture:
                    query = direction == OrderDirection.Ascending
                        ? query.OrderBy(x => x.YearOfManufacture)
                        : query.OrderByDescending(x => x.YearOfManufacture);
                    break;

                case VehicleSort.Mileage:
                    query = direction == OrderDirection.Ascending
                        ? query.OrderBy(x => x.Mileage)
                        : query.OrderByDescending(x => x.Mileage);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(filter.OrderBy), "Unsupported sort field.");
            }
            
        }

        if (filter.Page.HasValue && filter.PageSize.HasValue && filter.Page.Value > 0)
        {
            return await query.PaginateAsync(filter.Page.Value, filter.PageSize.Value);
        }

        return await query.PaginateAsync(1, int.MaxValue);
    }

    private IQueryable<Vehicle> GetFilteredVehiclesQuery(VehicleFilter filter)
    {
        var query = dbContext.Vehicles.Include(x => x.Manufacturer).AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(filter.Model))
        {
            filter.Model = filter.Model?.Trim() ?? string.Empty;
            var pattern = "%" + filter.Model + "%";
            query = query.Where(m => EF.Functions.ILike(m.Model, pattern));
        }

        if (filter.ManufacturerId != null)
        {
            query = query.Where(x => x.ManufacturerId == filter.ManufacturerId);
        }

        if (filter.ManufacturerIds.Count > 0)
        {
            query = query.Where(x => filter.ManufacturerIds.Contains(x.ManufacturerId));
        }

        if (filter.BodyType != null)
        {
            query = query.Where(x => x.BodyType == filter.BodyType);
        }

        if (filter.Condition != null)
        {
            query = query.Where(x => x.Condition == filter.Condition);
        }

        if (filter.FuelType != null)
        {
            query = query.Where(x => x.FuelType == filter.FuelType);
        }

        if (filter.AddedToInventoryRange != null)
        {
            if (filter.AddedToInventoryRange.Start != null)
            {
                query = query.Where(x => x.AddedToInventory >= filter.AddedToInventoryRange.Start);
            }

            if (filter.AddedToInventoryRange.End != null)
            {
                query = query.Where(x => x.AddedToInventory <= filter.AddedToInventoryRange.End);
            }
        }

        if (filter.YearOfManufactureRange != null)
        {
            if (filter.YearOfManufactureRange.Start != null)
            {
                query = query.Where(x => x.YearOfManufacture >= filter.YearOfManufactureRange.Start);
            }

            if (filter.YearOfManufactureRange.End != null)
            {
                query = query.Where(x => x.YearOfManufacture <= filter.YearOfManufactureRange.End);
            }
        }

        if (filter.MileageRange != null)
        {
            if (filter.MileageRange.Start != null)
            {
                query = query.Where(x => x.Mileage >= filter.MileageRange.Start);
            }

            if (filter.MileageRange.End != null)
            {
                query = query.Where(x => x.Mileage <= filter.MileageRange.End);
            }
        }

        return query;
    }
}
