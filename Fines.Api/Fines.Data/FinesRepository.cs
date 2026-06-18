using Fines.Core.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Fines.Data;

public class FinesRepository : IFinesRepository
{
    private readonly FinesDbContext _context;

    public FinesRepository(FinesDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FinesResponse>> GetFinesAsync(FineFilter filter, CancellationToken cancellationToken = default)
    {
        var query = _context.Fines.AsQueryable();

        if (filter.FineDate.HasValue)
        {
            var fineDate = filter.FineDate.Value.Date;
            query = query.Where(f => f.FineDate.Date == fineDate);
        }

        if (filter.FineType.HasValue)
        {
            var fineType = filter.FineType.Value;
            query = query.Where(f => f.FineType == fineType);
        }

        if (!string.IsNullOrWhiteSpace(filter.VehicleRegNo))
        {
            var vehicleRegNo = filter.VehicleRegNo;
            query = query.Where(f => f.Vehicle.RegistrationNumber.Contains(vehicleRegNo));
        }

        // Project to the response in the query so only the required columns are
        // fetched, rather than materialising whole Fine/Vehicle/Customer entities.
        return await query
            .Select(f => new FinesResponse
            {
                Id = f.Id,
                FineNo = f.FineNo,
                FineDate = f.FineDate,
                FineType = f.FineType,
                VehicleRegNo = f.Vehicle.RegistrationNumber,
                VehicleDriverName = f.VehicleDriverName,
                CustomerName = f.Customer.CompanyName
            })
            .ToListAsync(cancellationToken);
    }
}
