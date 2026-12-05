using NetTopologySuite.Geometries;

namespace Shared.Domain.Entities
{
    public sealed class StationEntrance
    {
        public int IdEntrance { get; private set; }

        public int IdStation { get; private set; }
        public Stations Station { get; private set; } = default!;

        public int IdMetroLine { get; private set; }
        public MetroLine MetroLine { get; private set; } = default!;

        public string EntranceName { get; private set; } = string.Empty;

        public short Direction { get; private set; }

        public Point Coordinates { get; private set; } = default!;

        public bool IsActive { get; private set; }
    }
}
