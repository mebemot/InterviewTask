using Fines.Core.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Fines.Api;

[Route("api/[controller]")]
[ApiController]
public class FinesController : ControllerBase
{
    private readonly IFinesService _finesService;

    public FinesController(IFinesService finesService)
    {
        _finesService = finesService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FinesResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<FinesResponse>>> GetFines([FromQuery] FineFilter filter, CancellationToken cancellationToken)
    {
        var fines = await _finesService.GetFinesAsync(filter, cancellationToken);
        return Ok(fines);
    }
}
