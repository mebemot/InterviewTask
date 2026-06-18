using Fines.Core.Dtos;

public interface IFinesRepository
{
    Task<IEnumerable<FinesResponse>> GetFinesAsync(FineFilter filter, CancellationToken cancellationToken = default);
}
