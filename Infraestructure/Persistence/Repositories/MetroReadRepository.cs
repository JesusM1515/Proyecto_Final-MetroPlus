using Application.Abstractions.Contracts;
using Application.Features.MetroLines.DTOs;
using Application.Features.Routes.RoutePlanner.DTO;
using Application.Features.Stations.DTOs;
using Infraestructure.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Persistence.Repositories
{
    public sealed class MetroReadRepository(AppDbContext context) : IMetroReadRepository
    {
        public async Task<IReadOnlyList<StationDTO>> GetActiveStationsAsync(CancellationToken cancellationToken)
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
                ORDER BY IdStation;
                """).ToListAsync(cancellationToken);
        }//agregar join para que tambien traiga a que linea pertenece

        public async Task<IReadOnlyList<MetroLineDTO>> GetActiveMetroLinesAsync(CancellationToken cancellationToken)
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

        public async Task<IReadOnlyList<RouteConnectionDTO>> GetRouteConnectionsAsync(
            CancellationToken cancellationToken)
        {
            return await context.Database.SqlQuery<RouteConnectionDTO>($"""
                SELECT
                    sc.FromStationId AS "FromStationId",
                    sc.ToStationId AS "ToStationId",
                    sc.IdMetroLine AS "IdMetroLine",
                    sc.TravelTime AS "TravelTime"
                FROM StationConnection sc
                INNER JOIN Stations origin
                    ON origin.IdStation = sc.FromStationId
                INNER JOIN Stations destination
                    ON destination.IdStation = sc.ToStationId
                INNER JOIN MetroLine ml
                    ON ml.IdMetroLine = sc.IdMetroLine
                WHERE
                    origin.IsActive = TRUE
                    AND destination.IsActive = TRUE
                    AND ml.IsActive = TRUE
                ORDER BY
                    sc.IdMetroLine,
                    sc.FromStationId,
                    sc.ToStationId;
                """)
                .ToListAsync(cancellationToken);
        }
    }
}