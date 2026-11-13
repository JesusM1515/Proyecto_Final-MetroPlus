using Application.Features.MetroLines.DTOs;
using Application.Features.MetroLines.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.EndPoints
{
        [ApiController]
        [Route("api/[controller]")]
        public sealed class MetroLinesController(ISender sender) : ControllerBase
        {
            [HttpGet]
            [ProducesResponseType(typeof(IReadOnlyList<MetroLineDTO>), StatusCodes.Status200OK)]
            public async Task<ActionResult<IReadOnlyList<MetroLineDTO>>> GetMetroLines(
                CancellationToken cancellationToken)
            {
                var metroLines = await sender.Send(
                    new GetMetroLinesQuery(),
                    cancellationToken);

                return Ok(metroLines);
            }
        }
}
