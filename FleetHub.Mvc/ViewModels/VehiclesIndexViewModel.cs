using System.Collections.Generic;
using FleetHub.Logic.Filters;

namespace FleetHub.Mvc.ViewModels;

public class VehiclesIndexViewModel
{
    public VehicleFilter Filter { get; set; } = new();

    public List<VehicleViewModel> Items { get; set; } = new();

    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
