namespace Application.Features.Stations.DTOs
{
    public sealed record StationDTO(
    int IdStation,
    string StationName,
    double Latitude,
    double Longitude
);
}
