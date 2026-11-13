namespace Shared.Domain.Entities
{
    //Cuando una estación puede pertenecer a varias líneas, por ejemplo, si permite hacer transbordo/transfer
    /*StationId y MetroLineId son para identificar las relaciones mientras que, Station y MetroLine para navegar entre los objetos.
    De esta manera se cargan las relaciones de antemano y se evita tener que hacer dos consultas*/
    public sealed class LineStation
    {
        public int IdMetroLine { get; private set; }

        public MetroLine MetroLine { get; private set; } = default!;

        public int IdStation { get; private set; }

        public Stations Station { get; private set; } = default!;

        public int SequenceOrder { get; private set; }

        private LineStation() { }
    }

}
