using Fines.Core.Dtos;
using Fines.Core.Enums;
using Fines.Core.Exceptions;

namespace Fines.Services;

public class FinesService : IFinesService
{
    // Generous upper bound on the registration search term. A UK plate is well
    // under this; the cap simply bounds untrusted free-text input.
    private const int MaxVehicleRegNoLength = 20;

    private readonly IFinesRepository _finesRepository;

    public FinesService(IFinesRepository finesRepository)
    {
        _finesRepository = finesRepository;
    }

    public async Task<IEnumerable<FinesResponse>> GetFinesAsync(FineFilter filter, CancellationToken cancellationToken = default)
    {
        Validate(filter);
        return await _finesRepository.GetFinesAsync(filter, cancellationToken);
    }

    private static void Validate(FineFilter filter)
    {
        if (filter.FineType.HasValue && !Enum.IsDefined(typeof(FineType), filter.FineType.Value))
        {
            throw new ValidationException($"'{(int)filter.FineType.Value}' is not a valid fine type.");
        }

        if (filter.VehicleRegNo is { Length: > MaxVehicleRegNoLength })
        {
            throw new ValidationException($"Vehicle registration must be {MaxVehicleRegNoLength} characters or fewer.");
        }
    }
}
