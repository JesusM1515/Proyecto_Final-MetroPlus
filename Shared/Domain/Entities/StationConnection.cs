using System.ComponentModel.DataAnnotations;

namespace Shared.Domain.Entities
{
    //Representa las aristas del grafo que utilizará el algoritmo para calcular recorridos y ponderarlos por tiempo
    //Indica qué estaciones están conectadas entre si
    public sealed class StationConnection
    {
        public int IdStationConnection { get; private set; }

        public int FromStationId { get; private set; }

        public int ToStationId { get; private set; }

        public int IdMetroLine { get; private set; }

        public int TravelTime { get; private set; }

        private StationConnection() { }
    }
}