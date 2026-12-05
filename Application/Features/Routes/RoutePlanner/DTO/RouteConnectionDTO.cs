namespace Application.Features.Routes.RoutePlanner.DTO
{
    public sealed record RouteConnectionDTO(
      int FromStationId,
      int ToStationId,
      int IdMetroLine,
      int TravelTime
    );
}
