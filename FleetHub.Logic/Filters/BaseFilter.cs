using FleetHub.Common;

namespace FleetHub.Logic.Filters;

public abstract class BaseFilter<TSortField>
{
    public int? Page { get; set; }
    
    public int? PageSize { get; set; }
    
    public OrderDirection? OrderDirection { get; set; }
    
    public TSortField? OrderBy { get; set; }
}
