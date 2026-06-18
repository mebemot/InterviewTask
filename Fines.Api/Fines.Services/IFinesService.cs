using Fines.Core.Dtos;

public interface IFinesService
{
    Task<IEnumerable<FinesResponse>> GetFinesAsync(CancellationToken cancellationToken = default);
}
