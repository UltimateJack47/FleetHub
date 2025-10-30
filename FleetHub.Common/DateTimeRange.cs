namespace FleetHub.Common;

public class DateTimeRange
{
    public DateTime? Start { get; set; }
    public DateTime? End { get; set; } = DateTime.UtcNow;
}
