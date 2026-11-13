using Application.Features.Stations.DTOs;
using Application.Features.Stations.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.EndPoints
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class StationsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<StationDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<StationDTO>>> GetStations(
            CancellationToken cancellationToken)
        {
            var stations = await sender.Send(
                new GetStationsQuery(),
                cancellationToken);

            return Ok(stations);
        }
    }
}
