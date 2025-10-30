using System.Reflection;
using FleetHub.Common;
using FleetHub.Logic.Filters;
using FleetHub.Logic.Services;
using FleetHub.Mvc.Infrastructure;
using FleetHub.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FleetHub.Mvc.Controllers;

public class VehiclesController(IVehicleService vehicleService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] VehicleFilter filter)
    {
        filter ??= new VehicleFilter();
        if (filter.Page == null || filter.Page <= 0) filter.Page = 1;
        if (filter.PageSize == null || filter.PageSize <= 0) filter.PageSize = 30;
        // Keep any provided sort as-is; otherwise default to AddedToInventory desc for initial load
        if (filter.OrderBy == null) filter.OrderBy = VehicleSort.AddedToInventory;
        filter.OrderDirection ??= OrderDirection.Descending;

        var result = await vehicleService.GetFilteredVehiclesAsync(filter);

        var model = new VehiclesIndexViewModel
        {
            Filter = filter,
            Items = result.Items.Select(x => x.ToVehicleViewModel()).ToList(),
        };

        // Extract pagination metadata via reflection
        model.Page = GetIntProperty(result, "CurrentPage") ?? filter.Page.Value;
        model.PageSize = GetIntProperty(result, "PageSize") ?? filter.PageSize.Value;
        model.TotalPages = GetIntProperty(result, "TotalPages") ?? 1;
        model.TotalCount = GetIntProperty(result, "TotalItems") ?? 0;

        return View(model);
    }

    private static int? GetIntProperty(object obj, string name)
    {
        var prop = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
        var val = prop?.GetValue(obj);
        if (val == null) return null;
        if (val is int i) return i;
        if (int.TryParse(val.ToString(), out var parsed)) return parsed;
        return null;
    }

    [HttpGet]
    public async Task<IActionResult> CheckLicensePlate(string licensePlate, int? excludeId)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
            return Json(new { exists = false });
        var existing = await vehicleService.GetVehicleByLicensePlateAsync(licensePlate);
        var exists = existing != null && (!excludeId.HasValue || existing.Id != excludeId.Value);
        return Json(new { exists });
    }

    [HttpGet]
    public async Task<IActionResult> SearchManufacturers(string term, int take = 10)
    {
        var list = await vehicleService.SearchManufacturersAsync(term ?? string.Empty, take);
        return Json(list.Select(m => new { id = m.Id, name = m.Name }));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await vehicleService.GetVehicleByIdAsync(id);
        if (vehicle == null) return NotFound();
        return View(vehicle.ToVehicleViewModel());
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var vehicle = await vehicleService.GetVehicleByIdAsync(id);
        if (vehicle == null) return NotFound();
        return Json(vehicle.ToVehicleViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] VehicleViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existing = await vehicleService.GetVehicleByLicensePlateAsync(viewModel.LicensePlate);
        if (existing != null)
        {
            return Conflict(new { message = "Vehicle with the same License Plate already exists." });
        }

        // Manually map to entity to avoid requiring nested Manufacturer in the VM for create
        var entity = viewModel.ToVehicle();
        entity.AddedToInventory =
            viewModel.AddedToInventory == default ? DateTime.UtcNow : NormalizeToUtc(viewModel.AddedToInventory);

        var created = await vehicleService.CreateVehicleAsync(entity);
        return Json(new { success = true, id = created.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Update([FromForm] VehicleViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var byLp = await vehicleService.GetVehicleByLicensePlateAsync(viewModel.LicensePlate);
        if (byLp != null && byLp.Id != viewModel.Id)
        {
            return Conflict(new { message = "Vehicle with the same License Plate already exists." });
        }

        var entity = viewModel.ToVehicle();
        entity.AddedToInventory = entity.AddedToInventory == default ? DateTime.UtcNow : NormalizeToUtc(entity.AddedToInventory);

        var updated = await vehicleService.UpdateVehicleAsync(viewModel.Id, entity);
        if (updated == null) return NotFound();
        return Json(new { success = true, id = updated.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await vehicleService.DeleteVehicleAsync(id);
        if (!ok) return NotFound();
        return Json(new { success = true });
    }

    private static DateTime NormalizeToUtc(DateTime date)
    {
        return date.Kind switch
        {
            DateTimeKind.Utc => date,
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => DateTime.SpecifyKind(date, DateTimeKind.Local).ToUniversalTime() // Treat unspecified as local (typical for deserialized values without timezone)
        };
    }
}
