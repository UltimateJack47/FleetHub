using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FleetHub.Mvc.Models;
using FleetHub.Mvc.ViewModels;
using FleetHub.Logic.Services;
using FleetHub.Logic.Filters;
using FleetHub.Data.Entities.Enums;
using FleetHub.Common;

namespace FleetHub.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly IVehicleService _vehicleService;

    public HomeController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    public async Task<IActionResult> Index()
    {
        // Prepare filters and query counts in parallel
        var total = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter());
        var under100k = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { MileageRange = new NumberRange { End = 100_000 } });
        var overEq100k = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { MileageRange = new NumberRange { Start = 100_000 } });

        var petrol = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { FuelType = FuelType.Petrol });
        var diesel = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { FuelType = FuelType.Diesel });
        var altElectric = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { FuelType = FuelType.Electric });
        var altHybrid = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { FuelType = FuelType.Hybrid });
        var altOther = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { FuelType = FuelType.Other });

        var excellent = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { Condition = Condition.New });
        var used = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { Condition = Condition.Used });
        var poor = await _vehicleService.GetFilteredVehiclesCountAsync(new VehicleFilter { Condition = Condition.Damaged });

        var vm = new HomeDashboardViewModel
        {
            TotalVehicles = total,
            Under100kKm = under100k,
            OverOrEqual100kKm = overEq100k,
            PetrolCount = petrol,
            DieselCount = diesel,
            AlternativeFuelCount = altElectric + altHybrid + altOther,
            NewConditionCount = excellent,
            DamagedConditionCount = poor,
            UsedConditionCount = used
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel {RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier});
    }
}
