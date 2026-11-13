using NetTopologySuite.Geometries;

namespace Shared.Domain.Entities
{
    //Las coordenadas permiten ubicar la estación en Leaflet sobre OpenStreetMap
    //Estaciones fisicas del metro
    public sealed class Stations
    {
        public int IdStation { get; private set; }

        public string StationName { get; private set; } = string.Empty;

        public Point Coordinates { get; private set; } = default!;

        public bool IsActive { get; private set; } = true;

        private Stations() { }
    }
}
