using Application.Abstractions.Persistence;
using Application.Features.MetroLines.DTOs;
using Application.Features.Stations.DTOs;
using Infraestructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Persistence.Repositories
{
    public sealed class MetroReadRepository(AppDbContext context) : IMetroReadRepository
    {
        public async Task<IReadOnlyList<StationDTO>> GetActiveStationsAsync(
            CancellationToken cancellationToken)
        {//Se utiliza sql explicito por que LINQ no sabe manejar bien la variable GEOGRAPHY y da error
            //En la consulta se cambian temporalmente los valores de GEOGRAPHY a GEOMETRY para poder traer las cordenadas sin errores
            return await context.Database.SqlQuery<StationDTO>($"""
                 SELECT
                IdStation AS "IdStation",
                StationName AS "StationName",
                ST_Y(coordinates::geometry) AS "Latitude",
                ST_X(coordinates::geometry) AS "Longitude"

                FROM Stations
                WHERE IsActive = TRUE
                ORDER BY StationName;
                """).ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<MetroLineDTO>> GetActiveMetroLinesAsync(
            CancellationToken cancellationToken)
        {//Se mantiene LINQ en la consulta por comodidad
            return await context.MetroLine
                .AsNoTracking()
                .Where(l => l.IsActive)
                .OrderBy(l => l.IdMetroLine)
                .Select(l => new MetroLineDTO(
                    l.IdMetroLine,
                    l.NameMetroLine,
                    l.LineColor
                ))
                .ToListAsync(cancellationToken);
        }
    }
}
