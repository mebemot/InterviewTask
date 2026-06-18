using Fines.Core.Enums;

namespace Fines.Core.Dtos;

/// <summary>
/// Optional filters for querying fines. Any combination may be supplied;
/// a null property means that field is not filtered on.
/// </summary>
public record FineFilter
{
    public DateTime? FineDate { get; set; }
    public FineType? FineType { get; set; }
    public string? VehicleRegNo { get; set; }
}
