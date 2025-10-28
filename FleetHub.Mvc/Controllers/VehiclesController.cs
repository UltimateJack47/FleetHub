using FleetHub.Common;
using FleetHub.Logic.Filters;
using FleetHub.Logic.Services;
using FleetHub.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace FleetHub.Mvc.Controllers;

public class VehiclesController(IVehicleService vehicleService) : Controller
{

    // GET
    public async Task<IActionResult> Index()
    {
        var vehicles = await vehicleService.GetAllVehiclesAsync(new VehicleFilter()
        {
            Page = 1,
            PageSize = 30,
            OrderBy = VehicleSort.AddedToInventory,
            OrderDirection = OrderDirection.Descending
        });

        var viewModels = vehicles.Select(x => x.ToVehicleViewModel()).ToList();
        return View(viewModels);
        
    }
}
