namespace FleetHub.Mvc.ViewModels;

public class HomeDashboardViewModel
{
    // Totals
    public int TotalVehicles { get; set; }

    // By mileage
    public int Under100kKm { get; set; }
    public int OverOrEqual100kKm { get; set; }

    // By fuel
    public int PetrolCount { get; set; }
    public int DieselCount { get; set; }
    public int AlternativeFuelCount { get; set; } // Electric + Hybrid + Other

    // By condition
    public int NewConditionCount { get; set; }
    public int UsedConditionCount { get; set; }
    public int DamagedConditionCount { get; set; }
    public int RefurbishedConditionCount { get; set; }
}
